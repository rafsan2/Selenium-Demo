using AmazoneDemo.Drivers;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmazoneDemo.Helpers
{
    internal class CommonHelper
    {

        public static void Pause(int secondsToPause = 5000)
        {
            Thread.Sleep(secondsToPause);
        }

        public static void WaitForElementToLoad(By locator, int seconds = 30)
        {
            WebDriverWait wait = new WebDriverWait(Driver.driver, new TimeSpan(0, 0, seconds));
            wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(locator));
        }

        public static void WaitForElementToBeClickable(By locator, int seconds = 30)
        {
            WebDriverWait wait = new WebDriverWait(Driver.driver, new TimeSpan(0, 0, seconds));
            wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        }

        public static void WaitForElementToLoad(IWebElement element, int seconds = 30)
        {
            WebDriverWait wait = new WebDriverWait(Driver.driver, new TimeSpan(0, 0, seconds));
            wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(new ReadOnlyCollection<IWebElement>(new List<IWebElement> { element })));
            Pause(300);
        }

        public static void ScrollToElement(IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)Driver.driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }

        public static bool ElementHasClass(IWebElement element, string cssClass)
        {
            return element.GetAttribute("class").Contains(cssClass);
        }

        public static bool GetCheckBoxValueById(string elementId)
        {
            var jsExecutor = (IJavaScriptExecutor)Driver.driver;
            var result = jsExecutor.ExecuteScript($"return $('#{elementId}')[0].checked");

            return (bool)result;
        }

        public static string GetCurrentPageTitle()
        {
            return Driver.driver.Title;
        }

    }
}
