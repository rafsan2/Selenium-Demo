using AmazoneDemo.Framework;
using AmazoneDemo.Models;
using Newtonsoft.Json;

namespace AmazoneDemo.Helpers
{
    internal class DataLoader
    {

        public static TestData ReadDataFromJsonFile()
        {

            TestData testData;
            using (StreamReader r = new StreamReader($"TestData/testdata.json"))
            {
                string json = r.ReadToEnd();
                testData = JsonConvert.DeserializeObject<TestData>(json);
            }
            return testData;


        }

    }
}
