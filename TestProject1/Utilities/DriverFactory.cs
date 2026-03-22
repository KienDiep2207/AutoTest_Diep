using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace ParaBankTest.Utilities
{
    public class DriverFactory
    {
        public static IWebDriver InitDriver()
        {
            IWebDriver driver = new ChromeDriver();

            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl(
                "https://parabank.parasoft.com/parabank/index.htm"
            );

            return driver;
        }
    }
}
