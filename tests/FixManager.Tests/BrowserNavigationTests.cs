
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace FixManager.Tests;

public class BrowserNavigationTests
{
    [Fact]
    public void HomePage_ShouldRedirectToLogin_WhenUserIsNotAuthenticated()
    {
        var options = new ChromeOptions();

        options.BinaryLocation = "/usr/bin/google-chrome";
        options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--window-size=1365,900");

        using var driver = new ChromeDriver(options);

        driver.Navigate().GoToUrl("http://localhost:5000");

        Assert.Contains(
            "/Identity/Account/Login",
            driver.Url
        );
    }
}

