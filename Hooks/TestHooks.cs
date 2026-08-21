using Module6_Task2.Driver;
using Module6_Task2.Support;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module6_Task2.Hooks
{
    [Binding]
    public class TestHooks
    {
        private readonly Support.TestContext _testContext;

        public TestHooks(Support.TestContext testContext)
        {
            _testContext = testContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            _testContext.StartDriver();
        }

        [AfterScenario]
        public void AfterScenario()
        {
            _testContext.StopDriver();
        }
    }
}
