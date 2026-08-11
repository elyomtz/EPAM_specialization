using Task_TAF.Business;
using Task_TAF.Test;

namespace Task_TAF.Tests
{
    public class FileDownloadTest : BaseTest
    {

        [Test]
        public void TestEpam_FileDownload()
        {
            FileDownload fileDownload = new FileDownload(driver);
            fileDownload.FileDownloadService();
            fileDownload.WaitForFileService();
            var result = fileDownload.FileExistsService();
            Assert.IsTrue(result);
        }

    }
}
