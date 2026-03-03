using OpenQA.Selenium;
using System.Diagnostics;


namespace AmazoneDemo.Drivers
{
    public class DisposeDriverService
    {

        private static readonly List<string> _processesToCheck =
            new()
            {
                "chromedriver"
            };

        public void CloseWebDriver(IWebDriver driver)
        {
            driver?.Dispose();
            var processes = Process.GetProcesses();
            foreach (var process in processes)
            {
                try
                {
                    var shouldKill = false;
                    foreach (var processName in _processesToCheck)
                    {
                        if (process.ProcessName.ToLower().Contains(processName))
                        {
                            shouldKill = true;
                            break;
                        }
                    }

                    if (shouldKill)
                    {
                        process.Kill();
                    }
                }
                catch (Exception)
                {
                }
            }
        }

    }




}
