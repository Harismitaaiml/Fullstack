using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace SchoolPortal.Selenium;

/// <summary>
/// Base class for every Selenium test: opens a fresh browser before each test and
/// closes it afterwards. Selenium Manager (built into Selenium 4) downloads the
/// matching ChromeDriver / EdgeDriver automatically.
///
/// Settings (optional environment variables):
///   SCHOOLPORTAL_URL   default https://localhost:44312/part2/   (the Part 2 React app on the shared API)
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
        BaseUrl = (Environment.GetEnvironmentVariable("SCHOOLPORTAL_URL") ?? "https://localhost:44312/part2/").TrimEnd('/') + "/";
        var headless = string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);
        var browser = (Environment.GetEnvironmentVariable("BROWSER") ?? (ChromeInstalled() ? "chrome" : "edge")).ToLowerInvariant();

        if (browser == "edge")
        {
            var options = new EdgeOptions { AcceptInsecureCertificates = true };   // IIS Express dev certificate
            if (headless) options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1280,900");
            options.AddArgument("-inprivate");
            QuietPasswordManager(options);
            Driver = new EdgeDriver(options);
        }
        else
        {
            var options = new ChromeOptions { AcceptInsecureCertificates = true };
            if (headless) options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1280,900");
            options.AddArgument("--incognito");
            QuietPasswordManager(options);
            Driver = new ChromeDriver(options);
        }

        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
    }

    /// <summary>
    /// Chrome and Edge show "Save password?" and "Change your password" (leaked password)
    /// popups after a login. Those popups block clicks and typing on the page, so they
    /// are switched off for the test browser.
    /// </summary>
    private static void QuietPasswordManager(OpenQA.Selenium.Chromium.ChromiumOptions options)
    {
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        options.AddArgument("--disable-features=PasswordLeakDetection,PasswordManagerOnboarding,msEdgePasswordMonitor");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--no-first-run");
        options.AddArgument("--no-default-browser-check");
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

    protected IWebElement WaitFor(By by)
    {
        try
        {
            return Wait.Until(d =>
            {
                var found = d.FindElements(by);
                return found.Count > 0 && found[0].Displayed ? found[0] : null;
            })!;
        }
        catch (WebDriverTimeoutException ex)
        {
            throw new WebDriverTimeoutException(
                $"Element {by} did not appear. Page was {Driver.Url}. Screenshot: {SaveScreenshot()}", ex);
        }
    }

    /// <summary>Saves what the browser shows right now (used when a wait fails).</summary>
    protected string SaveScreenshot()
    {
        try
        {
            var folder = Path.Combine(AppContext.BaseDirectory, "selenium-screenshots");
            Directory.CreateDirectory(folder);
            var file = Path.Combine(folder, $"failure-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png");
            ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
            return file;
        }
        catch (Exception e)
        {
            return "(could not save: " + e.Message + ")";
        }
    }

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
