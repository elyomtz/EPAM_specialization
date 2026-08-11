using Task_TAF.Business;
using Task_TAF.Test;

namespace Task_TAF.Tests
{
    public class SearchKeywordsTest : BaseTest
    {
        [TestCase("BLOCKCHAIN", "Cloud", "Automation")]
        public void TestEpam_FindKeywords(string keyword1, string keyword2, string keyword3)
        {

            SearchKeywords searchKeywords = new SearchKeywords(driver);
            searchKeywords.SearchKeywordsService(keyword1, keyword2, keyword3);
            var result = searchKeywords.ValidateResultsService(keyword1, keyword2, keyword3);
            Assert.IsTrue(result);
        }
    }
}
