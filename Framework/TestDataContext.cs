using AmazoneDemo.Helpers;
using AmazoneDemo.Models;
using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmazoneDemo.Framework
{
    public static class TestDataContext
    {

        static TestDataContext()
        {

            TestData = DataLoader.ReadDataFromJsonFile();


        }

        public static TestData TestData { get; set; }

        public static string URL => TestData.URL;

        public static string searchText => TestData.searchText;

    }
}
