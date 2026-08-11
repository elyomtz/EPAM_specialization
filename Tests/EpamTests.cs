using OpenQA.Selenium;
using Task_PageObjectPattern.Driver;
using Task_PageObjectPattern.Pages;

namespace Task_PageObjectPattern.Tests
{
    public class Tests
    {
        IWebDriver? driver;
        [SetUp]
        public void Setup()
        {
        }

        [TestCase("BLOCKCHAIN", "Cloud", "Automation")]
        public void TestEpam_FindKeywords(string keyword1, string keyword2, string keyword3)
        {
            driver = DriverFactory.InitDriver();
            SearchForKeywords searchForKeywords = new SearchForKeywords(driver);

            searchForKeywords.Navigate();
            
            searchForKeywords.GlobalSearch(driver,keyword1,keyword2,keyword3);
            
            bool result = searchForKeywords.ValidateResults(driver, keyword1, keyword2, keyword3);

            if (result)
            {
                Console.WriteLine("Keywords found in the links");
                Assert.Pass();
            }
            else
            {
                Console.WriteLine("Keywords missing");
                Assert.Fail();
            }
        }

        [TestCase("java", "Argentina")]
        public void TestEpam_FindRemoteJob(string programmingLanguage, string country)
        {
            driver = DriverFactory.InitDriver();
            SearchRemoteJob searchRemoteJob = new SearchRemoteJob(driver);
            searchRemoteJob.Navigate();
            searchRemoteJob.ClickOnCareers();
            searchRemoteJob.StartSearch();
            searchRemoteJob.SearchProgrammingLanguage(programmingLanguage);
            searchRemoteJob.FindCountry(country);
            searchRemoteJob.SelectRemote();
            searchRemoteJob.SearchJob();
            bool searchResult = searchRemoteJob.ClickLastElement();
            bool searchLastElement = searchRemoteJob.FindTextFromSearch(programmingLanguage);

            if (!searchResult || !searchLastElement)
            {
                Console.WriteLine("Remote job not found");
                Assert.Fail();
            }
            else
            {
                Console.WriteLine("Remote job found");
                Assert.Pass();
            }
        }

        [TestCase(@"C:\Downloads", "Code-Of-Conduct_01_26.pdf")]
        public void Test_Epam_DownloadFile(string downloadFolder, string fileName) 
        {
            driver = DriverFactory.InitDownloadDriver(downloadFolder);
            FileDownload fileDownload = new FileDownload(driver);
            fileDownload.Navigate();
            fileDownload.DownloadFile(driver,downloadFolder,fileName);
            fileDownload.WaitForFile(downloadFolder, fileName, TimeSpan.FromSeconds(10));
            bool fileResult = fileDownload.FileExists(downloadFolder, fileName);

            if (fileResult)
            {
                Console.WriteLine("File has been downloaded");
                Assert.Pass();
            }
            else
            {
                Console.WriteLine("File couldn't be downloaded");
                Assert.Fail();
            }
        }

        [TestCase(3)]
        public void Test_Epam_ValidateTitleInsights(int clicks) 
        {
            driver = DriverFactory.InitDriver();
            ArticleMatches articleMatches = new ArticleMatches(driver);
            articleMatches.Navigate();
            articleMatches.ClickOnInsights();
            int result = articleMatches.ClickCarouselArrow(clicks);
            List<string> slidesText = articleMatches.GetSlidesTexts();
            articleMatches.ClickReadMoreBtn(result);
            bool validationResult = articleMatches.CompareTexts(slidesText);

            if (validationResult)
            {
                Console.WriteLine("Text matches in the article");
                Assert.Pass();
            }
            else
            {
                Console.WriteLine("Text in the article doesn't with the link");
                Assert.Fail();
            }
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Close();
            DriverFactory.QuitDriver();
        }

    }
}