using log4net;
using OpenQA.Selenium;
using Task_TAF.Core.Configuration;
using Task_TAF.Core.Logger;

namespace Task_TAF.Core.Pages
{
    public class EpamPage_FileDownload : BasePage
    {
        public EpamPage_FileDownload(IWebDriver driver) : base(driver)
        {
        }

        private readonly By fileLink = By.XPath("//a[contains(@href,'Code-Of-Conduct')]");
        private readonly By cookiesBtn = By.Id("onetrust-accept-btn-handler");
        private readonly ILog logger = LoggerManager.Create<EpamPage_FileDownload>();

        public void DownloadFile(IWebDriver driver)
        {
            var folder = ConfigurationManager.Settings.DownloadPath;

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            WaitAndClick(cookiesBtn);
            Click(fileLink);
            Click(fileLink);
        }

        public void WaitForFile()
        {
            var folder = ConfigurationManager.Settings.DownloadPath;
            var fileName = ConfigurationManager.Settings.FileName;
            var timeout = ConfigurationManager.Settings.TimeoutSeconds;

            string finalPath = Path.Combine(folder, fileName);
            string tempPath = finalPath + ".crdownload";

            DateTime end = DateTime.Now.Add(TimeSpan.FromSeconds(timeout));

            while (DateTime.Now < end)
            {
                if (File.Exists(finalPath) && !File.Exists(tempPath))
                    return;

                Thread.Sleep(500);
            }

            throw new TimeoutException($"File '{fileName}' was not downloaded.");
        }

        public bool FileExists()
        {
            var folder = ConfigurationManager.Settings.DownloadPath;
            var fileName = ConfigurationManager.Settings.FileName;
            var result = File.Exists(Path.Combine(folder, fileName));
            if (!result)
            {
                logger.Info($"File '{fileName}' was not downloaded.");
                return false;
            }
            return true;
        }

    }
}
