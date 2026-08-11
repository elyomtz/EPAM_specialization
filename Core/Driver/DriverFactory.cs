using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using Task_TAF.Core.Configuration;

namespace Task_TAF.Core.DriverFactory
{
    public static class DriverFactory
    {
        private static IWebDriver? driver;

        public static IWebDriver InitDriver()
        {
            string browser = ConfigurationManager.Settings.Browser;

            switch (browser.ToLower())
            {
                case "chrome":
                    var downloadFolder = ConfigurationManager.Settings.DownloadPath;
                    var chromeOptions = new ChromeOptions();
                    chromeOptions.AddUserProfilePreference("download.default_directory", downloadFolder);
                    chromeOptions.AddUserProfilePreference("download.prompt_for_download", false);
                    chromeOptions.AddUserProfilePreference("download.directory_upgrade", true);
                    chromeOptions.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
                    chromeOptions.AddUserProfilePreference("safebrowsing.enabled", true);
                    driver = new ChromeDriver(chromeOptions);
                    break;

                case "edge":
                    driver = new EdgeDriver();
                    break;

                case "firefox":
                    driver = new FirefoxDriver();
                    break;

                default:
                    throw new ArgumentException("Unsopported browser");
            }

            driver.Manage().Window.Maximize();
            return driver;
        }

        public static void QuitDriver()
        {
            driver?.Quit();
        }

    }
}
