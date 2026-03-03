using AmazoneDemo.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmazoneDemo.StepDefinitions
{

    [Binding]
    public class AmazonSearchStepDefinitions
    {

        [Given(@"I navigated to Amazon Web Page")]
        public void GivenInavigatedtoAmazonWebPage()
        {

            AmazonHomePageActions.NavigateToAmazonWebPage();

        }

        [When(@"Amazon web page is displayed")]
        public void WhenAmazonwebpageisdisplayed()
        {

            AmazonHomePageActions.VerifyHomePageTitle();

        }

        [When(@"I click dropdown for search")]
        public void Iclickdropdownforsearch()
        {

            AmazonHomePageActions.clickSearchDropDown();

        }

        [When(@"I select element from the dropdown")]
        public void Iselectelementfromthedropdown()
        {

            AmazonHomePageActions.chooseSearchOption();

        }

        [When(@"I insert text for search")]
        public void Iinserttextforsearch()
        {

            AmazonHomePageActions.insertSearchText();

        }

        [When(@"I click search button")]
        public void Iclicksearchbutton()
        {
            AmazonHomePageActions.clickSearchButton();
        }


        [Then(@"Search result is displayed")]
        public void Searchresultisdisplayedn()
        {

            //AmazonHomePageActions.clickSearchButton();
            Console.WriteLine("Browser will be closed automatically");

        }


    }

}
