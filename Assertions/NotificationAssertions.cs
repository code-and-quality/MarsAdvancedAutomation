using MarsAdvancedAutomation.Helpers;
using MarsAdvancedAutomation.Models;
using MarsAdvancedAutomation.Pages;
using MarsAdvancedAutomation.Tests;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsAdvancedAutomation.Assertions
{
    public class NotificationAssertions
    {
        private readonly IWebDriver driver;
        private readonly NotificationsPage Notifications;
        private readonly NotificationHelper NotificationHelper;
        private WaitHelper helpers;


        public NotificationAssertions(IWebDriver driver, NotificationsPage Notifications)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.Notifications = Notifications ?? throw new ArgumentNullException(nameof(Notifications));
            this.NotificationHelper = new NotificationHelper(driver);
            helpers = new WaitHelper(driver);
        }

        public void VerifyWhetherSkillRequestIsReceived()
        {
            helpers.Wait(3000); 
            Assert.That(Notifications.CheckNotificationMessageHeader().Text, Is.EqualTo(NotificationHelper.returnNotificationData().Notification.NotificationHeading));
        }

        internal void VerifyEmptyNotificationMessage()
        {
            helpers.Wait(3000);
            
            Assert.That(Notifications.EmptyNotificationMessageDisplayed().Text, Is.EqualTo(NotificationHelper.returnNotificationData().emptyNotificationMessage.EmptyNotificationMessageText));
        }

        internal void VerifyLoadMoreButton()
        {
            Assert.That(Notifications.LoadMoreButtonDisplayed().Displayed, Is.EqualTo(true));
        }

        internal void VerifyMarkAsRead()
        {
            Assert.That(Notifications.MarkAsRead().Displayed, Is.EqualTo(true));
        }

        internal void VerifySelectAllChecked()
        {
            Assert.IsTrue(Notifications.CheckboxDisplayed().Selected);
        }

        internal void VerifySelectAllUnchecked()
        {
            Assert.IsFalse(Notifications.CheckboxDisplayed().Selected);
        }
    }   
}
