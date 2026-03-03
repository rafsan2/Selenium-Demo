using AmazoneDemo.Drivers;
using AmazoneDemo.Framework;
using AmazoneDemo.Helpers;
using Assert = NUnit.Framework.Assert;
using AmazoneDemo.PageObjectModel;

using OpenQA.Selenium.Support.UI;

namespace AmazoneDemo.Actions
{
    public static class AmazonHomePageActions
    {

        public static void NavigateToAmazonWebPage()
        {


            Driver.driver.Navigate().GoToUrl(TestDataContext.URL);

        }

        public static void VerifyHomePageTitle()
        {


            CommonHelper.Pause();
            Assert.AreEqual(Constants.AmazonWebPageTitle, CommonHelper.GetCurrentPageTitle());
            CommonHelper.Pause();


        }

        public static void clickSearchDropDown()
        {

            var AmazonSearch = new AmazonSearch();
            AmazonSearch.searchDropDownClick.Click();

            CommonHelper.Pause();


        }

        public static void chooseSearchOption()
        {

            var AmazonSearch = new AmazonSearch();
            AmazonSearch.searchDropDownOption.Click();
            SelectElement searchOptionSelect = new SelectElement(AmazonSearch.searchDropDownClick);
            searchOptionSelect.SelectByIndex(4);

            CommonHelper.Pause();
        }

        public static void insertSearchText()
        {

            var AmazonSearch = new AmazonSearch();
            CommonHelper.WaitForElementToLoad(AmazonSearch.searchTextInput);
            AmazonSearch.searchTextInput.SendKeys(TestDataContext.searchText);

        }

        public static void clickSearchButton()
        {

            var AmazonSearch = new AmazonSearch();
            CommonHelper.WaitForElementToLoad(AmazonSearch.searchButton);
            AmazonSearch.searchButton.Click();

            CommonHelper.Pause();

        }

    }
}
