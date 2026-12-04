using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace SchoolPortalEF.Selenium;

/// <summary>
/// Base class for every Selenium test: opens a fresh browser before each test and
/// closes it afterwards. Selenium Manager (built into Selenium 4) downloads the
/// matching ChromeDriver / EdgeDriver automatically.
///
/// Settings (optional environment variables):
///   SCHOOLPORTAL_URL   default https://localhost:44313/   (the IIS Express address)
///   BROWSER            chrome or edge (default: Chrome if installed, otherwise Edge)
///   HEADLESS           true = no visible window (default false, so you can watch)
/// </summary>
public abstract class BrowserTestBase : IDisposable
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;
    protected readonly string BaseUrl;

    public const string TeacherEmail = "teacher@school.com";
    public const string TeacherPassword = "Teacher@123";
    public const string StudentEmail = "student@school.com";
    public const string StudentPassword = "Student@123";

    protected BrowserTestBase()
    {
        BaseUrl = (Environment.GetEnvironmentVariable("SCHOOLPORTAL_URL") ?? "https://localhost:44313/").TrimEnd('/') + "/";
        var headless = string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);
        var browser = (Environment.GetEnvironmentVariable("BROWSER") ?? (ChromeInstalled() ? "chrome" : "edge")).ToLowerInvariant();

        if (browser == "edge")
        {
            var options = new EdgeOptions { AcceptInsecureCertificates = true };   // IIS Express dev certificate
            if (headless) options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1280,900");
            Driver = new EdgeDriver(options);
        }
        else
        {
            var options = new ChromeOptions { AcceptInsecureCertificates = true };
            if (headless) options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1280,900");
            Driver = new ChromeDriver(options);
        }

        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
    }

    private static bool ChromeInstalled()
    {
        var local = Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? "";
        return new[]
        {
            @"C:\Program Files\Google\Chrome\Application\chrome.exe",
            @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
            Path.Combine(local, @"Google\Chrome\Application\chrome.exe")
        }.Any(File.Exists);
    }

    // ---------- helpers ----------

    protected void GoTo(string route) => Driver.Navigate().GoToUrl(BaseUrl + "#/" + route.TrimStart('/'));

    protected IWebElement WaitFor(By by) =>
        Wait.Until(d =>
        {
            var found = d.FindElements(by);
            return found.Count > 0 && found[0].Displayed ? found[0] : null;
        })!;

    protected void WaitForGone(By by) => Wait.Until(d => d.FindElements(by).Count == 0);

    protected void Type(By by, string text)
    {
        // Select-all + delete (instead of Clear) so React's onChange always fires.
        var input = WaitFor(by);
        input.SendKeys(Keys.Control + "a");
        input.SendKeys(Keys.Backspace);
        input.SendKeys(text);
    }

    protected void Login(string email, string password)
    {
        GoTo("login");
        Type(By.Id("login-email"), email);
        Type(By.Id("login-password"), password);
        WaitFor(By.Id("login-submit")).Click();
    }

    protected void WaitForCoursesPage() => WaitFor(By.Id("courses-page"));

    protected string? LocalStorage(string key) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("return window.localStorage.getItem(arguments[0]);", key) as string;

    protected static string Unique(string prefix) => $"{prefix}{Guid.NewGuid():N}"[..(prefix.Length + 8)];

    public void Dispose()
    {
        try { Driver.Quit(); } catch { /* browser already closed */ }
        GC.SuppressFinalize(this);
    }
}
