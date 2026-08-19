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
    public class ManageRequestPage
    {
        private readonly IWebDriver driver;
        private readonly By RequestDeclineButton = By.XPath("//*[@id='received-request-section']/div[2]/div[1]/table/tbody/tr/td[8]/button[2]");
        private readonly string RequestDeclinefirstString = "//*[@id='received-request-section']/div[2]/div[1]/table/tbody/tr[";
        private readonly string RequestDeclineSecondString = "]/td[8]/button[2]";
        private readonly By ManageRequestTab = By.XPath("//div[contains(text(),'Manage Requests')]");
        private readonly By ReceivedRequest = By.XPath("//*[@id=\"account-profile-section\"]/div/section[1]/div/div[1]/div/a[1]");
        private readonly By paginationNext = By.XPath("//div[contains(@class, 'semantic-ui-react-button-pagination')]/button[last()]");

        Helpers.WaitHelper helpers;





        public ManageRequestPage(IWebDriver driver)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            helpers = new Helpers.WaitHelper(driver);
        }

        public void ClickManageRequestTab()
        {
            Thread.Sleep(3000);
            driver.FindElement(ManageRequestTab).Click();
        }

        public void ClickRequestDeclineButton()
        {
            driver.FindElement(RequestDeclineButton).Click();
        }

        public void ClickReceivedRequest()
        {
            driver.FindElement(ReceivedRequest).Click();
        }

        public void ClickPaginationNext()
        {
            driver.FindElement(paginationNext).Click();
        }

        public void RequestsCleanUp()
        {
            Boolean lastPage = false;
            while (!lastPage)
            {
                try
                {
                    helpers.Wait(1000);
                    for(int i = 1; i<=10; i++)
                    {
                        helpers.Wait(1000);
                        try
                        {
                            driver.FindElement(By.XPath(RequestDeclinefirstString + i + RequestDeclineSecondString)).Click();
                        }
                        catch
                        {
                            continue;
                        }

                    }

                    ClickPaginationNext();
                }
                catch(Exception ex) 
                {
                        Console.WriteLine(ex);
                    lastPage = true;
                }
            }


        }
    }
}




