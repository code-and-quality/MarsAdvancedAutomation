using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;
using MarsAdvancedAutomation.Assertions;
using MarsAdvancedAutomation.Helpers;
using MarsAdvancedAutomation.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using static System.Collections.Specialized.BitVector32;

namespace MarsAdvancedAutomation.Pages
{
    public class NotificationsPage
    {
        private readonly IWebDriver driver; //Locators of Notification page
        private readonly WebDriverWait wait;
        private readonly WaitHelper waitHelper;
        private readonly ShareSkillAssertions shareSkillAssertions;
        private readonly ShareSkillsPage shareSkills;
        private readonly SkillHelper skillHelper;
        private readonly LoginHelper loginHelper;
        private readonly By NotificationMenu = By.XPath("//div[contains(text(),'Notification')]");
        private readonly By SelectAllTab = By.XPath("//*[@id=\"notification-section\"]/div[2]/div/div/div[3]/div[1]/div[1]");
        private readonly By UnselectAllTab = By.XPath("//*[@id=\"notification-section\"]/div[2]/div/div/div[3]/div[1]/div[2]");
        private readonly By SeeAllOption = By.XPath("//a[contains(text(), 'See All..')]");
        private readonly By SearchSkill = By.XPath("//input[@placeholder='Search skills']");
        //private readonly By SkillTitle = By.XPath("//*[@id=\"service-search-section\"]/div[2]/div/section/div/div[2]/div/div[2]/div/div/div[1]/div[1]/a[2]/p");
        private readonly By MessageEleemnt = By.XPath("//*[@id=\"service-detail-section\"]/div[2]/div/div[2]/div[2]/div[2]/div/div[2]/div/div[1]/textarea");
        private readonly By SignOutBtn = By.XPath("//button[text()='Sign Out']");
        private readonly By RequestNotificationMessage = By.XPath("//*[@id=\"account-profile-section\"]/div/div[1]/div[2]/div/div/div[2]/span/div/div[1]/div[2]/div/a/span");
        private readonly By NotificationHeader = By.XPath("//span[contains(text(),'Service Request')]");
        private readonly By LoadMoreBtn = By.XPath("//a[contains(text(), 'Load More..')]");
        private readonly By deleteBtn= By.XPath("//*[@id=\"notification-section\"]/div[2]/div/div/div[3]/div[1]/div[3]");
        private readonly By EmptyNotificationMessageElement = By.XPath("//*[@id=\"notification-section\"]/div[2]/div/div/div[3]/div[2]/span/div");
        private readonly By MarkAsReadElement = By.XPath("//*[@id=\"account-profile-section\"]/div/div[1]/div[2]/div/div/div[2]/span/div/div[1]/div[1]/center");
        private readonly By CheckboxElement = By.XPath("//*[@id=\"notification-section\"]/div[2]/div/div/div[3]/div[2]/span/span/div/div[1]/div/div/div[3]/input");
        //*[@id="sent-request-section"]/div[1]/div[2]/div/div/div/span/div/div[1]/div[1]/center/a
        //*[@id="account-profile-section"]/div/div[1]/div[2]/div/div/div[2]/span/div/div[1]/div[1]/center




        public NotificationsPage(IWebDriver driver)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));  //Constructor of notitification page
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            this.waitHelper = new WaitHelper(driver);
            this.shareSkillAssertions = new ShareSkillAssertions(driver, new ShareSkillsPage(driver));
            this.shareSkills = new ShareSkillsPage(driver);
            this.skillHelper = new SkillHelper(driver);
            this.loginHelper= new LoginHelper(driver);

        }


        public void ClickNotificationMenu()
        {
            waitHelper.Wait(3000);
            driver.FindElement(NotificationMenu).Click();
        }
        public void ClickUnselectAllOption()
        {
            waitHelper.Wait(3000);
            driver.FindElement(UnselectAllTab).Click();
        }

        //public void ClickSelectAllOption()
        //{
        //    waitHelper.Wait(3000);
        //    driver.FindElement(SelectAllTab).Click();
        //}

        public void ClickSeeAll()
        {
            waitHelper.Wait(3000);
            try
            {
                driver.FindElement(SeeAllOption).Click();

            }
            catch
            {
                // Handle the case where the element is not found
                Console.WriteLine("See All option not found.");
                //driver.FindElement(SeeAllOption).Click();
            }
        }
        public void SeeAllNotifications()
        {
            ClickNotificationMenu();
            ClickSeeAll();
        }

        public void SearchForSkill()
        {
            waitHelper.Wait(3000);
            var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");
            var searchInput = driver.FindElement(SearchSkill);
            searchInput.SendKeys(data.SearchSkill.title);
            searchInput.SendKeys(Keys.Enter);

        }
        public void DeleteNotifications()
        { 
            driver.FindElement(deleteBtn).Click();
        }

        public void NotificationsCleanup()
        {
            Boolean lastPage = false;
            while(!lastPage)
            {
                try
                {

                        ClickSelectAll();
                        waitHelper.Wait(3000);
                        DeleteNotifications();

                    //LoadMoreButtonDisplayed().Click();
                }
                catch
                {
                    lastPage = true;
                }
                //try
                //{
                //    if(!EmptyNotificationMessageDisplayed().Displayed)
                //    {
                //        ClickSelectAll();
                //        DeleteNotifications();
                //    }
                //}
                //catch
                //{
                //    //No action if no notifications are present
                //}

            }
            
        }

        public void EmptyNotificationMessage()
        {
            driver.FindElement(EmptyNotificationMessageElement);
        }

        public void SearchForSkill(int i)
        {
            waitHelper.Wait(3000);
            var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");
            var searchInput = driver.FindElement(SearchSkill);
            searchInput.SendKeys(data.CreateSkills[i].title);
            searchInput.SendKeys(Keys.Enter);

        }

        public void EnterMessage(string message)
        {
            var messageText = driver.FindElement(MessageEleemnt);
            messageText.SendKeys(message);
        }


        public void ClickSignOut()
        {
            driver.FindElement(SignOutBtn).Click();
        }
        public void ViewRequestMessage()
        {
            driver.FindElement(RequestNotificationMessage);
        }
        public IWebElement CheckNotificationMessageHeader()
        {
            var elements = driver.FindElements(NotificationHeader);
            return elements.FirstOrDefault(); // returns null if not present instead of throwing
        }

        public void CreateSkillAndSignOut()
        {
            ShareSkillData testData = SkillHelper.GetTestData();
            skillHelper.CreateSkill(testData.CreateSkills[0]);
            waitHelper.Wait(3000);
            ClickSignOut();
         
        }

        public IWebElement CheckboxDisplayed()
        {
            return driver.FindElement(CheckboxElement);
        }
        public void ClickSelectAll()
        {
            driver.FindElement(SelectAllTab).Click();
        }
        public IWebElement LoadMoreButtonDisplayed()
        {
            return driver.FindElement(LoadMoreBtn);
        }
        public IWebElement MarkAsRead()
        {
            return driver.FindElement(MarkAsReadElement);
        }

        public IWebElement EmptyNotificationMessageDisplayed()
        {
            return driver.FindElement(EmptyNotificationMessageElement);
        }



        public void CheckRequestReceived()
        {
            loginHelper.LoginAsValidUser();
            ClickNotificationMenu();
            CheckNotificationMessageHeader();
        }

    }
    }
