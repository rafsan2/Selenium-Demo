using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmazoneDemo.Helpers
{
    public class Constants
    {

        //Reporting
        public const string TimeStampFormat = "yyyy_Mmm_dd_hh_mm";
        public const string ExtentReportPath = "ExtentReports";
        public const string ExtentReportImagesPath = "ExtentReportsImages";

        //Amazon Home Page
        public const string searchDropDownClickXpath = "//select[@id='searchDropdownBox']";
        public const string searchDropDownOptionXpath = "//option[.='Baby']";
        public const string searchTextInputXpath = "//input[@id='twotabsearchtextbox']";
        public const string searchButtonXpath = "//input[@id='nav-search-submit-button']";

        //Page Title

        public const string AmazonWebPageTitle = "Amazon.com. Spend less. Smile more.";
    }
}
