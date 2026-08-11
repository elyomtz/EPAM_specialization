using Task_TAF.Business;
using Task_TAF.Test;

namespace Task_TAF.Tests
{
    public class SearchJobsTest : BaseTest
    {

        [TestCase("java", "Argentina")]
        public void TestEpam_SearchRemoteJob(string programmingLanguage, string country)
        {
            SearchRemoteJobs searchRemoteJobs = new SearchRemoteJobs(driver);
            searchRemoteJobs.SearchRemoteJobsService(country, programmingLanguage);
            var result = searchRemoteJobs.VerifySearchRemoteJobsResultsService(programmingLanguage);
            Assert.IsTrue(result);
        }
    }
}
