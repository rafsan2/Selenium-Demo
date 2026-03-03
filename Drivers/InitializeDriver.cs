using OpenQA.Selenium.Chrome;

namespace AmazoneDemo.Drivers
{
    internal class InitializeDriver
    {

        public static void InitDriver()
        {

            Driver.driver = new ChromeDriver();
            Driver.driver.Manage().Cookies.DeleteAllCookies();
            Driver.driver.Manage().Window.Maximize();
            Driver.WaitForElementUpTo(Driver.ElementsWaitingTimeout);

        }

    }
}
