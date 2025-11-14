using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumPom.Pages
{
    public class BasePage
    {
        protected IWebDriver Driver;

        protected WebDriverWait Wait;

        public BasePage(IWebDriver webDriver)
        {
            this.Driver = webDriver;
            this.Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        }
        protected IWebElement FindElement(By by)
        {
            return Wait.Until(ExpectedConditions.ElementIsVisible(by));
        }
        protected IReadOnlyCollection<IWebElement> FindElements(By by)
        {
            return Driver.FindElements(by);
        }
        protected void ClickElement(By by)
        {
            FindElement(by).Click();
        }
        protected void Type(By by, string value) 
        {
            var element = FindElement(by);
            element.Clear();
            element.SendKeys(value);
        }
        protected string GetElement(By by)
        {
            return FindElement(by).Text;
        }
    }
}