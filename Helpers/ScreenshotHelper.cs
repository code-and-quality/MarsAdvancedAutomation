using OpenQA.Selenium;

namespace MarsAdvancedAutomation.Helpers
{
    public static class ScreenshotHelper
    {
        public static string CaptureScreenshot(
            IWebDriver driver,
            string testName)
        {
            string screenshotFolder = Path.Combine(
                GetProjectRoot(),
                "Screenshots");

            Directory.CreateDirectory(screenshotFolder);

            string fileName =
                $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            string fullPath =
                Path.Combine(screenshotFolder, fileName);

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

            // Write the screenshot bytes directly to the file to ensure it is saved
            var bytes = screenshot.AsByteArray;
            File.WriteAllBytes(fullPath, bytes);

            return fullPath;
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