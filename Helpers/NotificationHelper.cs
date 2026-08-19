using MarsAdvancedAutomation.Assertions;
using MarsAdvancedAutomation.Models;
using MarsAdvancedAutomation.Pages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsAdvancedAutomation.Helpers
{
    public class NotificationHelper
    {
        private IWebDriver driver;
        private WaitHelper helpers;
        private NotificationsPage Notifications;


        public NotificationHelper(IWebDriver driver)
        {
            this.driver = driver;
            helpers = new WaitHelper(driver);
            Notifications = new NotificationsPage(driver);
        }

        public static NotificationData GetTestData()
        {
            var data = JsonReader.ReadJson<NotificationData>(@"TestData/NotificationData.json");
            return data;
        }

        public string returnNotificationTitle()
        {
            var data = JsonReader.ReadJson<NotificationData>(@"TestData/NotificationData.json");

            if (data == null)
                throw new InvalidOperationException("NotificationData.json could not be deserialized into NotificationData.");

            if (data.Notification == null)
                throw new InvalidOperationException("'Notification' section is missing from TestData/NotificationData.json.");

            if (string.IsNullOrWhiteSpace(data.Notification.NotificationHeading))
                throw new InvalidOperationException("NotificationHeading is missing or empty in TestData/NotificationData.json.");

            return data.Notification.NotificationHeading;
        }

        public NotificationData returnNotificationData()
        {
            var data = JsonReader.ReadJson<NotificationData>(@"TestData/NotificationData.json");

            if (data == null)
                throw new InvalidOperationException("NotificationData.json could not be deserialized into NotificationData.");

            return data;
        }

        public NotificationData GetNotificationData()
        {
            var data = JsonReader.ReadJson<NotificationData>(@"TestData/NotificationData.json");
            if (data == null)
                throw new InvalidOperationException("NotificationData.json could not be deserialized into NotificationData.");
            if (data.Notification == null)
                throw new InvalidOperationException("'Notification' section is missing from TestData/NotificationData.json.");
            return data;
        }

    }
}