using OpenQA.Selenium;

namespace Task_PageObjectPattern.Pages
{
    public class FileDownload : BasePage
    {
        //Locators
        private readonly By cookiesBtn = By.Id("onetrust-accept-btn-handler");
        private readonly By fileLink = By.XPath("//a[contains(@href,'Code-Of-Conduct')]");


        public FileDownload(IWebDriver driver) : base(driver)
        {
        }

        public void DownloadFile(IWebDriver driver, string folder, string fileName) 
        {
            WaitAndClick(cookiesBtn);

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            IWebElement link = driver.FindElement(fileLink);
            link.Click();
            link.Click();
        }

        public void WaitForFile(string folder, string fileName, TimeSpan timeout)
        {
            string finalPath = Path.Combine(folder, fileName);
            string tempPath = finalPath + ".crdownload";

            DateTime end = DateTime.Now.Add(timeout);

            while (DateTime.Now < end)
            {
                if (File.Exists(finalPath) && !File.Exists(tempPath))
                    return;

                Thread.Sleep(500);
            }

            throw new TimeoutException($"File '{fileName}' was not downloaded.");
        }

        public bool FileExists(string folder, string fileName)
        {
            return File.Exists(Path.Combine(folder, fileName));
        }

    }
}


