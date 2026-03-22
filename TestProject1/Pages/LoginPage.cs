using OpenQA.Selenium;

namespace ParaBankAutomation.Pages
{
    public class LoginPage
    {
        IWebDriver driver;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        IWebElement txtUsername => driver.FindElement(By.Name("username"));
        IWebElement txtPassword => driver.FindElement(By.Name("password"));
        IWebElement btnLogin => driver.FindElement(By.XPath("//input[@value='Log In']"));

        public void Login(string username, string password)
        {
            txtUsername.SendKeys(username);
            txtPassword.SendKeys(password);
            btnLogin.Click();
        }
    }
}
