using OpenQA.Selenium;

namespace SchoolPortal.Selenium;

/// <summary>
/// End-to-end tests: a real Chrome window clicks through the React app, which
/// calls the real Web API, which uses the real SQL Server database.
/// The app must already be running (F5 on IIS Express) before these run.
/// </summary>
public class SchoolPortalE2ETests : BrowserTestBase
{
    // ---------- 1. Registration and login ----------

    [Theory]
    [InlineData("Student")]
    [InlineData("Teacher")]
    public void Register_NewAccount_ThenLogin_ShowsCorrectRole(string designation)
    {
        // Arrange - a brand-new email every run so the test can be repeated
        var email = Unique(designation.ToLower()) + "@selenium.test";
        const string password = "Selenium@123";

        // Act - fill the registration form
        GoTo("register");
        Type(By.Id("reg-name"), "Selenium " + designation);
        var dob = WaitFor(By.Id("reg-dob"));
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "const s = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value').set;" +
            "s.call(arguments[0], '2001-04-15'); arguments[0].dispatchEvent(new Event('input', { bubbles: true }));" +
            "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));", dob);
        new OpenQA.Selenium.Support.UI.SelectElement(WaitFor(By.Id("reg-designation"))).SelectByValue(designation);
        Type(By.Id("reg-email"), email);
        Type(By.Id("reg-password"), password);
        WaitFor(By.Id("reg-submit")).Click();

        // Assert - redirected to login with a success message
        Assert.Contains("Account created", WaitFor(By.Id("login-info")).Text);

        // Act - log in with the new account
        Login(email, password);
        WaitForCoursesPage();

        // Assert - JWT stored and the role badge shows the right designation
        Assert.Contains(designation, WaitFor(By.Id("nav-role")).Text);
        Assert.Contains("\"token\"", LocalStorage("schoolPortal.part2.session") ?? "");
    }

    [Fact]
    public void Login_WrongPassword_ShowsError_AndStaysOnLoginPage()
    {
        Login(TeacherEmail, "wrong-password");

        Assert.Contains("Invalid email or password", WaitFor(By.Id("login-error")).Text);
        Assert.Null(LocalStorage("schoolPortal.part2.session"));
        Assert.Contains("#/login", Driver.Url);
    }

    // ---------- 2. Teacher full CRUD through the UI ----------

    [Fact]
    public void Teacher_CanCreate_Read_Update_AndDelete_ACourse()
    {
        Login(TeacherEmail, TeacherPassword);
        WaitForCoursesPage();
        var title = Unique("Selenium Course ");
        var newTitle = title + " (edited)";

        // CREATE
        Type(By.Id("course-title"), title);
        Type(By.Id("course-description"), "Created by Selenium");
        Type(By.Id("course-credits"), "4");
        WaitFor(By.Id("course-submit")).Click();

        // READ - the new row appears in the table
        var row = WaitFor(By.XPath($"//tr[contains(@class,'course-row')][td[normalize-space()='{title}']]"));
        Assert.Contains("4", row.Text);

        // UPDATE
        row.FindElement(By.CssSelector(".btn-edit")).Click();
        Type(By.Id("course-title"), newTitle);
        WaitFor(By.Id("course-submit")).Click();
        var editedRow = WaitFor(By.XPath($"//tr[contains(@class,'course-row')][td[normalize-space()='{newTitle}']]"));

        // DELETE
        editedRow.FindElement(By.CssSelector(".btn-delete")).Click();
        WaitForGone(By.XPath($"//tr[contains(@class,'course-row')][td[normalize-space()='{newTitle}']]"));
    }

    // ---------- 3. Student read-only access enforcement ----------

    [Fact]
    public void Student_SeesCourses_ButNoCreateEditOrDeleteControls()
    {
        Login(StudentEmail, StudentPassword);
        WaitForCoursesPage();

        WaitFor(By.CssSelector(".course-row"));                                  // can read
        Assert.Empty(Driver.FindElements(By.Id("course-form")));                // no add form
        Assert.Empty(Driver.FindElements(By.CssSelector(".btn-edit")));         // no edit
        Assert.Empty(Driver.FindElements(By.CssSelector(".btn-delete")));       // no delete
        Assert.True(WaitFor(By.Id("readonly-note")).Displayed);
    }

    [Fact]
    public void Student_CallingTheApiDirectlyFromTheBrowser_IsRejectedWith403()
    {
        // Even if a student bypasses the UI, the server enforces the Teacher role.
        Login(StudentEmail, StudentPassword);
        WaitForCoursesPage();

        var status = ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
            const done = arguments[arguments.length - 1];
            const token = JSON.parse(localStorage.getItem('schoolPortal.part2.session')).token;
            fetch('/api/codefirst/courses', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'Authorization': 'Bearer ' + token },
                body: JSON.stringify({ title: 'Hacked', credits: 3 })
            }).then(r => done(r.status)).catch(() => done(-1));");

        Assert.Equal(403L, Convert.ToInt64(status));
    }

    // ---------- 4. Logout ----------

    [Fact]
    public void Logout_ClearsSession_AndBlocksTheCoursesPage()
    {
        Login(TeacherEmail, TeacherPassword);
        WaitForCoursesPage();

        WaitFor(By.Id("logout-button")).Click();
        WaitFor(By.Id("login-form"));
        Assert.Null(LocalStorage("schoolPortal.part2.session"));

        // Trying to open the protected page again sends you back to login
        GoTo("courses");
        WaitFor(By.Id("login-form"));
        Assert.Contains("#/login", Driver.Url);
    }
}
