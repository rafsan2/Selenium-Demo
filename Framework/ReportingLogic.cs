using AmazoneDemo.Drivers;
using HtmlAgilityPack;
using OpenQA.Selenium;
using PuppeteerSharp;
using System.Drawing.Imaging;
using System.Drawing;
using AmazoneDemo.Helpers;

namespace AmazoneDemo.Framework
{
    public class ReportingLogic
    {

        public static string reportPath;

        public static Dictionary<string, string> reportLogs = new Dictionary<string, string>();

        public static string ExtentReportPath()
        {

            return Path.Combine(Environment.CurrentDirectory, Constants.ExtentReportPath);

        }

        public static string ExtentReportImagesPath()
        {

            return Path.Combine(ExtentReportPath(), Constants.ExtentReportPath);

        }

        public static string TimeStamp()
        {

            return DateTime.Now.ToString(Constants.TimeStampFormat);

        }

        public static void CreateOutputDirectories()
        {

            bool extentExists = Directory.Exists(ExtentReportPath());
            bool extentImagesExists = Directory.Exists(ExtentReportImagesPath());

            if (!extentExists) Directory.CreateDirectory(ExtentReportPath());
            if (!extentImagesExists) Directory.CreateDirectory(ExtentReportImagesPath());


        }

        public static string CaptureAndSaveScreenShot()
        {

            string imgBase;
            var randoNamem = $"{TimeStamp()}_{Guid.NewGuid().ToString("n").Substring(0, 8)}";
            ITakesScreenshot ts = (ITakesScreenshot)Driver.driver;
            Screenshot screenshot = ts.GetScreenshot();

            string temppath = Path.Combine(ExtentReportImagesPath(), "temp.png");
            string filepath = Path.Combine(ExtentReportImagesPath(), randoNamem + ".png");

            screenshot.SaveAsFile(temppath, ScreenshotImageFormat.Png);

            Font drawFont = new Font("Arial", 14);
            SolidBrush drawBrush = new SolidBrush(Color.Black);
            float x = 5.0F;
            float y = 5.0F;
            StringFormat drawFormat = new StringFormat();
            drawFormat.FormatFlags = StringFormatFlags.NoWrap;

            Image myImage = Image.FromFile(temppath);
            using (Graphics g = Graphics.FromImage(myImage))
            {
                g.DrawString(DateTime.Now.ToString($"{Constants.TimeStampFormat}"), drawFont, drawBrush, x, y, drawFormat);
            }
            myImage.Save(filepath, ImageFormat.Jpeg);
            myImage.Dispose();

            byte[] imageArray = File.ReadAllBytes(filepath);
            string base64ImageRepresentation = Convert.ToBase64String(imageArray);

            string reportImgNode = $"<br><img src = 'data:image/png;base64, {base64ImageRepresentation}' width = '800' height = '400'> ";
            return reportImgNode;

        }

        private static void SimplifyHtmlReport()
        {
            HtmlDocument doc = new HtmlDocument();
            doc.Load(reportPath);

            var head = doc.DocumentNode.SelectSingleNode("//head");
            head.RemoveAllChildren();

            HtmlNode fontAwesome = HtmlNode.CreateNode("<link href=\"https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css\" rel=\"stylesheet\" />");
            head.AppendChild(fontAwesome);

            HtmlNode sparkStyle = HtmlNode.CreateNode("<link href=\"spark-style.css\" rel=\"stylesheet\" />");
            head.AppendChild(sparkStyle);

            var script = doc.DocumentNode.Descendants().Where(x => x.Name == "script" && x.OuterHtml.Contains("statusGroup")).FirstOrDefault();
            var htmlNodes = doc.DocumentNode.Descendants().Where(x => x.HasClass("test-contents"));
            var dashboardNode = doc.DocumentNode.Descendants().FirstOrDefault(x => x.HasClass("dashboard-view"));
            var body = doc.DocumentNode.SelectSingleNode("//body");

            var testContentNodes = new HtmlNodeCollection(body);
            //testContentNodes.Add(dashboardNode);
            testContentNodes.Add(script);

            HtmlNode mainScript = HtmlNode.CreateNode("<script src=\"main.js\"></script>");
            testContentNodes.Add(mainScript);

            foreach (var node in htmlNodes)
            {
                node.Attributes["class"].Value = "test-contents";
                testContentNodes.Add(node);
            }

            body.RemoveAllChildren();
            body.AppendChildren(testContentNodes);

            doc.Save(reportPath.Replace("index", "index-generated"));
        }

        private static async Task<bool> ConverHtmlToPdf(string pdfReportName)
        {
            await new BrowserFetcher().DownloadAsync(BrowserFetcher.DefaultChromiumRevision);
            var options = new LaunchOptions
            {
                Headless = true
            };
            using (var browser = await Puppeteer.LaunchAsync(options))
            {
                using (var page = await browser.NewPageAsync())
                {
                    await page.GoToAsync(reportPath.Replace("index", "index-generated"));
                    Thread.Sleep(2000);

                    PdfOptions pdfOptions = new PdfOptions();
                    pdfOptions.PrintBackground = true;
                    await page.PdfAsync(pdfReportName, pdfOptions);

                    return true;
                }
            }

        }

        public static void GeneratePdfReport()
        {
            var pdfReportName = reportPath.Replace("index.html", $"Report{TimeStamp()}.pdf");
            SimplifyHtmlReport();
            _ = ConverHtmlToPdf(pdfReportName).Result;
        }

        public static string GetReportLogsAndFlush()
        {
            string reportlogsHtmlText = string.Empty;

            foreach (var rl in reportLogs)
            {
                reportlogsHtmlText += $"<br>{rl.Key}: {rl.Value}";
            }

            reportLogs.Clear();

            return reportlogsHtmlText;
        }


    }

}

