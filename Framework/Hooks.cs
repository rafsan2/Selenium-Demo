using AmazoneDemo.Drivers;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmazoneDemo.Framework
{

    [Binding]
    public class Hooks
    {

        DisposeDriverService DisposeDriver;

        private static ExtentTest featureName;
        private static ExtentTest scenario;
        private static ExtentReports extent;

        [BeforeScenario]
        public void Initialize(ScenarioContext scenarioContext)
        {
            DisposeDriver = new DisposeDriverService();
            DisposeDriver.CloseWebDriver(Driver.driver);

            InitializeDriver.InitDriver();
            scenario = featureName.CreateNode<Scenario>(scenarioContext.ScenarioInfo.Title);
            scenario.Log(Status.Info, scenarioContext.ScenarioInfo.Description);
        }

        [AfterScenario]
        public void CleanUp()
        {
            DisposeDriver = new DisposeDriverService();
            Driver.driver.Quit();
            DisposeDriver.CloseWebDriver(Driver.driver);
        }

        [BeforeTestRun]
        public static void InitializeReport()
        {
            ReportingLogic.CreateOutputDirectories();

            string path = Path.Combine(ReportingLogic.ExtentReportPath(), "index.html");
            ReportingLogic.reportPath = path;
            var htmlReporter = new ExtentHtmlReporter(path);

            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        [AfterTestRun]
        public static void TearDownReport()
        {
            extent.Flush();
            ReportingLogic.GeneratePdfReport();
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            featureName = extent.CreateTest<Feature>(featureContext.FeatureInfo.Title);
        }

        [AfterStep]
        public void InsertReportingSteps(ScenarioContext scenarioContext)
        {
            var stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            var reportLogs = ReportingLogic.GetReportLogsAndFlush();

            if (scenarioContext.StepContext.Status == ScenarioExecutionStatus.OK)
            {
                switch (stepType)
                {
                    case "Given":
                        scenario.CreateNode<Given>(scenarioContext.StepContext.StepInfo.Text)
                            .Info(DateTime.Now.ToString("G"))
                            .Info(reportLogs);
                        break;
                    case "When":
                        scenario.CreateNode<When>(scenarioContext.StepContext.StepInfo.Text)
                            .Info(reportLogs)
                            .Info(ReportingLogic.CaptureAndSaveScreenShot());
                        break;
                    case "Then":
                        scenario.CreateNode<Then>(scenarioContext.StepContext.StepInfo.Text)
                            .Info(reportLogs)
                            .Info(ReportingLogic.CaptureAndSaveScreenShot());


                        break;
                }
            }
            else if (scenarioContext.StepContext.Status == ScenarioExecutionStatus.TestError)
            {
                switch (stepType)
                {
                    case "Given":
                        scenario.CreateNode<Given>(scenarioContext.StepContext.StepInfo.Text)
                            .Info(reportLogs)
                            .Info(scenarioContext.TestError.Message)
                            .Info(scenarioContext.TestError.StackTrace)
                            .Fail(ReportingLogic.CaptureAndSaveScreenShot());

                        break;
                    case "When":
                        scenario.CreateNode<When>(scenarioContext.StepContext.StepInfo.Text)
                            .Info(reportLogs)
                            .Info(scenarioContext.TestError.Message)
                            .Info(scenarioContext.TestError.StackTrace)
                            .Fail(ReportingLogic.CaptureAndSaveScreenShot());
                        break;
                    case "Then":
                        scenario.CreateNode<Then>(scenarioContext.StepContext.StepInfo.Text)
                            .Info(reportLogs)
                            .Info(scenarioContext.TestError.Message)
                            .Info(scenarioContext.TestError.StackTrace)
                            .Fail(ReportingLogic.CaptureAndSaveScreenShot());
                        break;
                }
            }
        }


    }


}
