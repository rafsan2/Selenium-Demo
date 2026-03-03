using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmazoneDemo.Drivers
{
    public static class Driver
    {

        public static int ElementsWaitingTimeout = 30;

        public static IWebDriver driver { get; set; }

        public static void WaitForElementUpTo(int seconds = 30)
        {

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(seconds);

        }

    }
}
