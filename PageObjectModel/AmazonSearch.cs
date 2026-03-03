using AmazoneDemo.Drivers;
using AmazoneDemo.Helpers;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;


namespace AmazoneDemo.PageObjectModel
{
    public class AmazonSearch
    {


        public AmazonSearch()
        {

            PageFactory.InitElements(Driver.driver, this);

        }

        [FindsBy(How = How.XPath, Using = Constants.searchDropDownClickXpath)]
        public IWebElement searchDropDownClick { get; private set; }

        [FindsBy(How = How.XPath, Using = Constants.searchDropDownOptionXpath)]
        public IWebElement searchDropDownOption { get; private set; }

        [FindsBy(How = How.XPath, Using = Constants.searchTextInputXpath)]
        public IWebElement searchTextInput { get; private set; }

        [FindsBy(How = How.XPath, Using = Constants.searchButtonXpath)]
        public IWebElement searchButton { get; private set; }

    }
}
