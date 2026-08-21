using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System.Diagnostics;

namespace MarsAdvancedAutomation.Helpers
{
    public static class ExtentReportManager
    {
        public static ExtentReports Extent;
        public static ExtentTest Test;
        public static string reportPath;

        public static void InitializeReport()
        {
            string reportFolder = Path.Combine(
                GetProjectRoot(),
                "Reports");

            Directory.CreateDirectory(reportFolder);

            // store the path in the static field so other methods can reference it
            reportPath = Path.Combine(
                reportFolder,
                $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

            var sparkReporter = new ExtentSparkReporter(reportPath);

            sparkReporter.Config.DocumentTitle = "Mars Automation Report";
            sparkReporter.Config.ReportName = "Automation Test Results";

            Extent = new ExtentReports();
            Extent.AttachReporter(sparkReporter);

            Extent.AddSystemInfo("Project", "Mars Advanced Automation");
            Extent.AddSystemInfo("Framework", "Selenium NUnit");
            Extent.AddSystemInfo("Tester", "Lija");
        }

        public static void FlushReport()
        {
            Extent?.Flush();
            try
            {
                if (!string.IsNullOrEmpty(reportPath) && File.Exists(reportPath))
                {
                    System.Diagnostics.Process.Start(new ProcessStartInfo
                    {
                        FileName = reportPath,
                        UseShellExecute = true
                    });
                }
            }
            catch
            {
                // ignore any failures when attempting to open the report automatically
            }
        }

        private static string GetProjectRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                // Look for common project/solution markers
                if (dir.GetFiles("*.slnx").Any() ||
                    dir.GetFiles("*.sln").Any() ||
                    dir.GetFiles("*.csproj").Any() ||
                    Directory.Exists(Path.Combine(dir.FullName, ".git")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }

            // Fallback: go up a few levels from the base directory (handles bin/Debug/netX folders)
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        }
    }
}