using log4net;
using OpenQA.Selenium;
using Task_TAF.Core.Pages;
using Task_TAF.Core.Logger;

namespace Task_TAF.Business
{
    public class ReadArticles
    {
        private readonly IWebDriver driver;
        private readonly EpamPage_ReadArticles readArticles;
        private readonly ILog logger = LoggerManager.Create<FileDownload>();

        public ReadArticles(IWebDriver driver)
        {
            this.driver = driver;
            readArticles = new EpamPage_ReadArticles(driver);
        }

        public List<string> ReadArticlesService(int clicks) 
        {
            logger.Info("Navigating to EPAM website");
            readArticles.NavigateToEpam();
            logger.Info("Clicking the Insights button");
            readArticles.ClickOnInsights();
            logger.Info("Clicking on the carousel arrows");
            int result = readArticles.ClickCarouselArrow(clicks);
            List<string> slidesText = readArticles.GetSlidesTexts();
            logger.Info("Clicking the Read More button");
            readArticles.ClickReadMoreBtn(result);
            return slidesText;
        }

        public bool CompareTextsService(List<string> textsSlidesInsights) 
        {
            logger.Info("Comparing if the Article contains the text that was displayed on the carousel slide");
            return readArticles.CompareTexts(textsSlidesInsights);
        }
    }
}
