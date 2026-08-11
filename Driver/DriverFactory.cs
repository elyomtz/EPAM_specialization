using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Task_PageObjectPattern.Driver
{
    public static class DriverFactory
    {
        private static IWebDriver? driver;

        public static IWebDriver InitDriver()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            return driver;
        }

        public static void QuitDriver() 
        {
            driver?.Quit();
        }

        public static IWebDriver? InitDownloadDriver(string downloadFolder)
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddUserProfilePreference("download.default_directory", downloadFolder);
            chromeOptions.AddUserProfilePreference("download.prompt_for_download", false); 
            chromeOptions.AddUserProfilePreference("download.directory_upgrade", true);
            chromeOptions.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
            chromeOptions.AddUserProfilePreference("safebrowsing.enabled", true);
            driver = new ChromeDriver(chromeOptions);
            driver.Manage().Window.Maximize();
            return driver;
        }

    }
}
