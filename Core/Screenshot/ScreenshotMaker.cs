using OpenQA.Selenium;
using Task_TAF.Core.Configuration;

namespace Task_TAF.Core.Screenshot
{
    public class ScreenshotMaker
    {
        private readonly IWebDriver driver;

        public ScreenshotMaker(IWebDriver driver)
        {
            this.driver = driver;
        }

        public string Capture(string testName)
        {
            var screenshotDriver = (ITakesScreenshot)driver;

            var screenshot = screenshotDriver.GetScreenshot();

            var folder = Path.Combine(AppContext.BaseDirectory, ConfigurationManager.Settings.ScreenshotPath);

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            var fileName = $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            var filePath = Path.Combine(folder, fileName);

            screenshot.SaveAsFile(filePath);

            return filePath;
        }
    }
}
