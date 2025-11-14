using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V140.Network;

namespace SeleniumPom.Pages
{
    public class LoginPage : BasePage
    {
        private readonly By usernameField = By.Id("user-name");
        private readonly By passwordField = By.Name("password");
        private readonly By loginButton = By.XPath("//input[@type='submit']");
        private readonly By errorMessage = By.XPath("//h3[@data-test='error']");
        public LoginPage(IWebDriver driver) : base(driver)
        {

        }
        public void InputUsername(string username)
        {
            Type(usernameField, username);
        }
        public void InputPassword(string password)
        {
            Type(usernameField, password);
        }
        public void ClickLoginButton()
        {
            ClickElement(loginButton);
        }
        public string GetErrorMessage()
        {
            return GetElement(errorMessage);
        }
    }
}