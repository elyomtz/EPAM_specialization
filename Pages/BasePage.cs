using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Task_PageObjectPattern.Configuration;

namespace Task_PageObjectPattern.Pages
{
    public class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }
        public void Navigate()
        {
            var url = ConfigurationManager.Settings.BaseUrl;
            driver.Navigate().GoToUrl(url);
        }

        protected IWebElement WaitForElement(By locator)
        {
            try
            {
                return wait.Until(driver => driver.FindElement(locator));
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new Exception($"Element not found: {locator}", ex);
            }
        }

        public void Click(By locator)
        {
            try
            {
                WaitForElement(locator).Click();
            }
            catch (Exception ex)
            {
                throw new Exception($"Unable to click element: {locator}", ex);
            }
        }

        protected void EnterText(By locator, string text)
        {
            try
            {
                var element = WaitUntilVisible(locator);
                element.Clear();
                element.SendKeys(text);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unable to enter text in: {locator}", ex);
            }
        }

        protected void WaitAndClick(By locator)
        {
            int attempts = 0;
            var explicitWait = new WebDriverWait(driver, TimeSpan.FromSeconds(10))
            {
                PollingInterval = TimeSpan.FromSeconds(0.25)
            };

            while (attempts < 3)
            {
                try
                {
                    IWebElement elemToFound = explicitWait.Until(driver =>
                    {
                        var elem = driver.FindElement(locator);
                        return elem.Displayed ? elem : null;
                    });
                    elemToFound.Click();
                    break;
                }
                catch (Exception)
                {
                    attempts++;
                    Console.WriteLine("Element not found, trying again");
                }
            }
        }

        public IWebElement WaitUntilVisible(By locator)
        {
            return wait.Until(driver =>
            {
                var element = driver.FindElement(locator);

                return element.Displayed
                    ? element
                    : null;
            })!;
        }

        public IReadOnlyCollection<IWebElement> WaitForElementsVisible(By locator)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            return wait.Until(d =>
            {
                var elements = d.FindElements(locator);

                return elements.Count > 0 && elements.All(e => e.Displayed)
                    ? elements
                    : null;
            });
        }

    }
}
