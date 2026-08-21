using Module6_Task1.Drivers;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using Reqnroll;

namespace Module6_Task1.StepDefinitions
{
    [Binding]
    public class ValidateNavigationStepDefinitions
    {
        private readonly ScenarioContext scenarioContext;
        private IWebDriver driver;

        public ValidateNavigationStepDefinitions(ScenarioContext scenarioContext) 
        {
            this.scenarioContext = scenarioContext;
        }

        [Given("I open the browser")]
        public void GivenIOpenTheBrowser()
        {
            driver = DriverFactory.CreateDriver();
            scenarioContext.Set(driver);
        }

        [When("I navigate to {string}")]
        public void WhenINavigateTo(string url)
        {
            driver.Navigate().GoToUrl(url);
        }

        [When("I click the button that accept the cookies")]
        public void WhenIClickTheButtonThatAcceptTheCookies()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.FindElement(By.Id("onetrust-accept-btn-handler"))).Click();
        }

        [When("I select the {string} link in the main navigation menu")]
        public void WhenISelectTheLinkInTheMainNavigationMenu(string services)
        {
            IWebElement link = driver.FindElement(By.LinkText("Services"));
            Actions action = new Actions(driver);
            action.MoveToElement(link).Perform();
        }

        [When("From the dropdown I click service category (.*)")]
        public void WhenFromTheDropdownIClickServiceCategory(string category)
        {
            driver.FindElement(By.LinkText(category)).Click();
        }

        [Then("the page title should contain category (.*)")]
        public void ThenThePageTitleShouldContainCategory(string category)
        {
            string result = driver.Title;

            Assert.That(driver.Title, Does.Contain(category));
        }

        [AfterScenario]
        public void AfterScenario()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }

    }
}
