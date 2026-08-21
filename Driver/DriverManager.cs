using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module6_Task2.Driver
{
    public class DriverManager
    {
        public IWebDriver Driver { get; }

        public DriverManager() 
        {
            Driver = new DriverFactory().CreateDriver();
        }

        public void QuitDriver()
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }
}
