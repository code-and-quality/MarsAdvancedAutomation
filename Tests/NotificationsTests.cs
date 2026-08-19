using MarsAdvancedAutomation.Assertions;
using MarsAdvancedAutomation.Base;
using MarsAdvancedAutomation.Helpers;
using MarsAdvancedAutomation.Models;
using MarsAdvancedAutomation.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace MarsAdvancedAutomation.Tests
{
    public class NotificationsTests:BaseTest
    {
        private WaitHelper helpers;
        private LoginHelper loginHelper;
        private ShareSkillsPage shareSkillsPage;
        private SkillHelper skillHelper;
        private NotificationAssertions notificationAssertions;
        private NotificationsPage Notifications;
        private ManageRequestPage manageRequestPage;



        [SetUp]
        public void SetupTest()
        {
            helpers = new WaitHelper(driver);
            loginHelper = new LoginHelper(driver);
            shareSkillsPage = new ShareSkillsPage(driver);
            skillHelper = new SkillHelper(driver);
            Notifications = new NotificationsPage(driver);
            manageRequestPage = new ManageRequestPage(driver);
            notificationAssertions = new NotificationAssertions(driver, Notifications);
            loginHelper.LoginAsValidUser();
            LoginAssertions.VerifySuccessfulLogin(driver);
        }

        [TearDown]
        public void TearDownTest()
        {
            //driver?.Quit();
            //driver?.Dispose();

            Notifications.ClickSignOut();
            loginHelper.LoginAsValidUser();
            manageRequestPage.ClickManageRequestTab();
            helpers.Wait(3000);
            manageRequestPage.ClickReceivedRequest();
            helpers.Wait(3000);
            manageRequestPage.RequestsCleanUp();
            shareSkillsPage.DeleteSkillCleanup();
            Notifications.ClickNotificationMenu();
            Notifications.ClickSeeAll();
            //helpers.Wait(3000);
            //Notifications.ClickSelectAll();
            helpers.Wait(3000);
            Notifications.NotificationsCleanup();

        }

        [Test]

        public void CheckifNotificationIsReceivedForSkillSwapRequestAndVerify()
        {
            NotificationData testDataNotifications = NotificationHelper.GetTestData();
            ShareSkillData testDataSkills = SkillHelper.GetTestData();

            skillHelper.CreateSkill(testDataSkills.CreateSkills[0]);
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsUserToRequestSkill();
            shareSkillsPage.SearchSkills(testDataSkills.SearchSkill.title);
            shareSkillsPage.ClickSkillTitle();
            skillHelper.ClickandAcceptRequest();
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsValidUser();
            Notifications.ClickNotificationMenu();
            notificationAssertions.VerifyWhetherSkillRequestIsReceived();

        }

        [Test]
        public void DeleteNotification()
        {
            //NotificationData testDataNotifications = NotificationHelper.GetTestData();
            ShareSkillData testDataSkills = SkillHelper.GetTestData();

            skillHelper.CreateSkill(testDataSkills.CreateSkills[0]);
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsUserToRequestSkill();
            Notifications.SearchForSkill();
            shareSkillsPage.ClickSkillTitle();
            skillHelper.ClickandAcceptRequest();
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsValidUser();
            Notifications.ClickNotificationMenu();
            Notifications.ClickSeeAll();
            helpers.Wait(3000);
            Notifications.ClickSelectAll();
            helpers.Wait(3000);
            Notifications.DeleteNotifications();
            helpers.Wait(3000);
            Notifications.NotificationsCleanup();
            helpers.Wait(3000);
            notificationAssertions.VerifyEmptyNotificationMessage();
        }
        [Test]
        public void MarkAsReadNotification()
        {
            //NotificationData testDataNotifications = NotificationHelper.GetTestData();
            ShareSkillData testDataSkills = SkillHelper.GetTestData();

            //Notifications.CreateSkillAndSignOut();
            skillHelper.CreateSkill(testDataSkills.CreateSkills[0]);
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsUserToRequestSkill();
            Notifications.SearchForSkill();
            shareSkillsPage.ClickSkillTitle();
            skillHelper.ClickandAcceptRequest();
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsValidUser();
            Notifications.ClickNotificationMenu();
            helpers.Wait(3000);
            Notifications.MarkAsRead();
            notificationAssertions.VerifyMarkAsRead();
        }

        [Test]
        public void SelectAndUnselectAllNotifications()
        {
            ShareSkillData testDataSkills = SkillHelper.GetTestData();

            skillHelper.CreateSkill(testDataSkills.CreateSkills[0]);
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsUserToRequestSkill();
            Notifications.SearchForSkill();
            shareSkillsPage.ClickSkillTitle();
            skillHelper.ClickandAcceptRequest();
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsValidUser();
            Notifications.ClickNotificationMenu();
            Notifications.SeeAllNotifications();
            Notifications.ClickSelectAll();
            notificationAssertions.VerifySelectAllChecked();
            Notifications.ClickUnselectAllOption();
            notificationAssertions.VerifySelectAllUnchecked();
        }

        [Test]
        public void VerifyLoadmoreNotifications()
        {
            ShareSkillData testDataSkills = SkillHelper.GetTestData();

            skillHelper.CreateMultipleSkill(10);
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsUserToRequestSkill();
            skillHelper.SendMultipleRequests(10, testDataSkills.CreateSkills);
            helpers.Wait(3000);
            Notifications.ClickSignOut();
            loginHelper.LoginAsValidUser();
            helpers.Wait(3000);
            Notifications.ClickNotificationMenu();
            Notifications.ClickSeeAll();
            notificationAssertions.VerifyLoadMoreButton();


        }


    }
}
