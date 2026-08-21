using Module6_Task2.Driver;
using OpenQA.Selenium;

namespace Module6_Task2.Support
{
    public class TestContext
    {
        private readonly DriverFactory _driverFactory;

        public IWebDriver? Driver { get; private set; }

        public TestContext(DriverFactory driverFactory)
        {
            _driverFactory = driverFactory;
        }

        public void StartDriver()
        {
            Driver = _driverFactory.CreateDriver();
        }

        public void StopDriver()
        {
            if (Driver == null)
                return;

            Driver.Quit();
            Driver.Dispose();

            Driver = null;
        }
    }
}
