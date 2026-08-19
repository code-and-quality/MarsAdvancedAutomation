using MarsAdvancedAutomation.Assertions;
using MarsAdvancedAutomation.Helpers;
using MarsAdvancedAutomation.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace MarsAdvancedAutomation.Pages
{
    public class ShareSkillsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly WaitHelper helpers;
        private readonly ShareSkillAssertions shareSkillAssertions;
        private readonly By shareSkillButton = By.XPath("//a[contains(text(),'Share Skill')]");
        private readonly By titleInput = By.Name("title");
        private readonly By descriptionInput = By.Name("description");
        private readonly By categoryDropdown = By.Name("categoryId");
        private readonly By subcategoryDropdown = By.Name("subcategoryId");
        private readonly By tagsInput = By.XPath("//input[@placeholder='Add new tag']");
        private readonly By serviceTypeHourly = By.XPath("//input[@name='serviceType' and @value='0']");
        private readonly By serviceTypeOneOff = By.XPath("//input[@name='serviceType' and @value='1']");
        private readonly By locationTypeOnSite = By.XPath("//input[@name='locationType' and @value='0']");
        private readonly By locationTypeOnline = By.XPath("//input[@name='locationType' and @value='1']");
        private readonly By skillTradeSkillExchange = By.XPath("//input[@name='skillTrades' and @value='0']");
        private readonly By skillTradeCredit = By.XPath("//input[@name='skillTrades' and @value='1']");
        private readonly By creditAmountInput = By.Name("skillExchangeCredit");
        //private readonly By skillExchangetag = By.Name("//*[@id=\"service-listing-section\"]/div[2]/div/form/div[8]/div[4]/div/div/div/div/div/input");
        private readonly By skillExchangetag = By.XPath("//h3[@id='requiredField' and contains(text(), 'Skill-Exchange')]/parent::div/following-sibling::div//input");
        private readonly By activeCheckbox = By.XPath("//input[@name='isActive' and @value='0']");
        private readonly By saveButton = By.XPath("//input[@value='Save']");
        private readonly By ManagelistingSaveBtn = By.XPath("//*[@id=\"service-listing-section\"]/div[2]/div/form/div[11]/div/input[1]");
        private readonly By editSkillBtn = By.XPath("//i[@class='outline write icon']");
        private readonly By editSubcategorydropdown = By.XPath("//select[@name='subcategoryId']");
        private readonly By managelistingbtn = By.XPath("//a[contains(text(),'Manage Listings')]");
        private readonly By searchskillsbtn = By.XPath("//input[@placeholder='Search skills']");
        private readonly By titlecolumn = By.XPath("//div[@id=\"listing-management-section\"]/div[2]/div[1]/div[1]/table/tbody/tr/td[3]");
        private readonly By searchskillsElement = By.XPath("//*[@id='service-search-section']/div[2]/div/section/div/div[2]/div/div[2]/div/div/div[1]/div[1]/a[2]/p");
        private readonly By Categorycolumn = By.XPath("//input[@placeholder='Search skills']");
        private readonly By Categoryfiltercolumn = By.XPath("//*[@id=\"service-search-section\"]/div[2]/div/section/div/div[1]/div[1]/div/a[2]");
        private readonly By SkillTitleBox = By.XPath("//*[@id=\"service-search-section\"]/div[2]/div/section/div/div[2]/div/div[2]/div/div/div[1]/div[1]/a[2]/p");
        private readonly By SubCategoryfiltercolumn = By.XPath("//*[@id=\"service-search-section\"]/div[2]/div/section/div/div[1]/div[1]/div/a[4]");
        private readonly By ManagelistingEditicon = By.XPath("//*[@id=\"listing-management-section\"]/div[2]/div[1]/div[1]/table/tbody/tr[1]/td[8]/div/button[2]");
        private readonly By ManageListingCategoryColumn = By.XPath("//*[@id=\"listing-management-section\"]/div[2]/div[1]/div[1]/table/tbody/tr/td[2]");
        private readonly By ListingTitleColumn = By.XPath("//*[@id=\"listing-management-section\"]/div[2]/div[1]/div[1]/table/tbody/tr/td[3]");
        private readonly By DeleteAlertYesButton = By.XPath("//button[text()='Yes']");
        private readonly By DeleteButton = By.XPath("//i[@class='remove icon']");
        private readonly By NoSkillsmessage = By.XPath("//*[@id=\"listing-management-section\"]/div[2]/h3");
        private readonly By FilterButton = By.XPath("//button[contains(text(),'Online')]");
        private readonly By RequestBtn = By.XPath("//*[@id=\"service-detail-section\"]/div[2]/div/div[2]/div[2]/div[2]/div/div[2]/div/div[3]");
        private readonly By RequestYesButton = By.XPath("//button[contains(text(),\"Yes\")]");
        public ShareSkillsPage(IWebDriver driver)//Inject IWebDriver directly
        {
            _driver = driver ?? throw new System.ArgumentNullException(nameof(driver));
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            helpers = new WaitHelper(_driver);
            //skillHelper = new SkillHelper(_driver);
            shareSkillAssertions = new ShareSkillAssertions(_driver, this);
        }

        public void ConfirmAlert()
        {
            _driver.FindElement(DeleteAlertYesButton).Click();
        }

        public void ClickDeleteButton()
        {
            _driver.FindElement(DeleteButton).Click();
        }
        public IWebElement NoSkillsMessage()
        {
            return _driver.FindElement(NoSkillsmessage);
        }

        public void ClickShareSkillButton()
        {
            _driver.FindElement(shareSkillButton).Click();
        }

        public void EnterTitle(string title)
        {
            _driver.FindElement(titleInput).SendKeys(title);
        }
        public void EnterDescription(string description)
        {
            _driver.FindElement(descriptionInput).SendKeys(description);
        }

        public SelectElement subCategoryDropdown()
        {
            var subcategorydropdown = _driver.FindElement(editSubcategorydropdown);
            var selectSubCategory = new SelectElement(subcategorydropdown);
            return selectSubCategory;
        }
        public void SelectCategory(string category, string subcategory)
        {
            var categoryElement = _driver.FindElement(categoryDropdown);
            var selectCategory = new SelectElement(categoryElement);
            selectCategory.SelectByText(category);
            var subcategoryElement = _driver.FindElement(subcategoryDropdown);
            var selectSubcategory = new SelectElement(subcategoryElement);
            selectSubcategory.SelectByText(subcategory);
        }
        public void ManagelistingSaveButton()
        {
            _driver.FindElement(ManagelistingSaveBtn).Click();
        }
        public IWebElement ManageListingcolumnverify()
        {
            helpers.Wait(3000);
            return _driver.FindElement(ManageListingCategoryColumn);
        }

        public IWebElement ManageListingTitleColumn()
        {
            helpers.Wait(3000);
            return _driver.FindElement(ListingTitleColumn);
        }

        public void EditSubCategory(EditShareSkills editShareSkills)
        {
            subCategoryDropdown().SelectByText(editShareSkills.editedsubcategory);
            ManagelistingSaveButton();
        }

        public void VerifySubcategoryUpdated(EditShareSkills editShareSkills)
        {
            shareSkillAssertions.VerifySkillEdited(editShareSkills.editedsubcategory, subCategoryDropdown());
        }


        public void EnterTags(string tags)
        {
            var tagsElement = _driver.FindElement(tagsInput);
            tagsElement.SendKeys(tags);
            tagsElement.SendKeys(Keys.Enter); // Press Enter to add the tag
        }
        public void SelectServiceType(string serviceType)
        {
            if (serviceType.Equals("Hourly", StringComparison.OrdinalIgnoreCase))
            {
                _driver.FindElement(serviceTypeHourly).Click();
            }
            else if (serviceType.Equals("One-Off", StringComparison.OrdinalIgnoreCase))
            {
                _driver.FindElement(serviceTypeOneOff).Click();
            }
        }

        public void SelectLocationType(string locationType)
        {
            if (locationType.Equals("On-Site", StringComparison.OrdinalIgnoreCase))
            {
                _driver.FindElement(locationTypeOnSite).Click();
            }
            else if (locationType.Equals("Online", StringComparison.OrdinalIgnoreCase))
            {
                _driver.FindElement(locationTypeOnline).Click();
            }
        }
        public void SelectSkillTrade(string skillTrade)
        {
            if (skillTrade.Equals("Skill-Exchange", StringComparison.OrdinalIgnoreCase))
            {
                _driver.FindElement(skillTradeSkillExchange).Click();
            }
            else if (skillTrade.Equals("Credit", StringComparison.OrdinalIgnoreCase))
            {
                _driver.FindElement(skillTradeCredit).Click();
            }
        }

        public void SkillExchange(string skillExchange)
        {
            var skillExchangeElement = _driver.FindElement(skillExchangetag);
            skillExchangeElement.SendKeys(skillExchange);
            skillExchangeElement.SendKeys(Keys.Enter); // Press Enter to add the skill exchange
        }

        public void ShareSkillSaveBtn()
        {
            _driver.FindElement(saveButton).Click();

        }

        public void ClickManageListingButton()
        {
            helpers.Wait(3000);
            _driver.FindElement(managelistingbtn).Click();
        }

        public IWebElement searchSkillBtn()
        {
            return _driver.FindElement(searchskillsbtn);
        }

        public void SearchSkills(string title)

        {
            helpers.Wait(3000);
            searchSkillBtn().SendKeys(title);
            searchSkillBtn().SendKeys(Keys.Enter);
            helpers.Wait(3000);
        }

        public IWebElement SearchSkillsElement()
        {
            return _driver.FindElement(searchskillsElement);
        }

        public void ClickManageListingEditIcon()
        {

            _driver.FindElement(ManagelistingEditicon).Click();
        }

        public IWebElement FilterBtn()
        {
            return _driver.FindElement(FilterButton);
        }

        public void CreateShareSkill(string title, string description, string category, string subcategory, string tags, string serviceType, string locationType, string skillTrade, string skillExchange, string Active)
        {

            ClickShareSkillButton();
            EnterTitle(title);
            EnterDescription(description);
            SelectCategory(category, subcategory);
            EnterTags(tags);
            SelectServiceType(serviceType);
            SelectLocationType(locationType);
            SelectSkillTrade(skillTrade);
            SkillExchange(skillExchange);
            //SetActiveStatus(Active);
            ShareSkillSaveBtn();
        }

        public void ManagelistingEditing()
        {
            ClickManageListingButton();
            ClickManageListingEditIcon();
        }

        public void ClickSkillTitle()
        {
            _driver.FindElement(SkillTitleBox).Click();
        }

        public void ClickRequestBtn()
        {
            _driver.FindElement(RequestBtn).Click();
        }

        public void ClickRequestYesButton()
        {

            _driver.FindElement(RequestYesButton).Click();
        }

        public void DeleteSkillCleanup()
        {
            Boolean lastPage = false;
            ClickManageListingButton();
            helpers.Wait(3000);

            while (!lastPage)
            {
                try
                {
                    helpers.Wait(2000);
                    ClickDeleteButton();
                    ConfirmAlert();

                }
                catch
                {
                    lastPage = true;
                }
            }
        }


        //public void SearchandSendRequest()
        //{
        //    SearchSkill();
        //    ClickRequestBtn();
        //}

        //public void SetActiveStatus(string Active)
        //{
        //    _driver.FindElement(activeCheckbox).Click();
        //}

        //public void ClickEditSkillButton()
        //{
        //    _driver.FindElement(editSkillBtn).Click();
        //}

        //public IWebElement ClickTitleColumn()
        //{
        //    helpers.Wait(3000);
        //    return _driver.FindElement(titlecolumn);
        //}

        //public IWebElement CategoryColumn()
        //{
        //    return _driver.FindElement(Categorycolumn);
        //}
        //public void ClickCategoryFilterColumn()
        //{
        //    helpers.Wait(3000);
        //    _driver.FindElement(Categoryfiltercolumn).Click();
        //}
        //public void ClickSubCategoryFilterColumn()
        //{
        //    helpers.Wait(3000);
        //    _driver.FindElement(SubCategoryfiltercolumn).Click();
        //}

        //public void CheckingResultsBasedonFilterSelected(SearchSkillsbasedonCategory searchSkillData)
        //{
        //    helpers.Wait(3000);
        //    shareSkills.FilterBtn().Click();
        //    helpers.Wait(3000);
        //    shareSkillAssertions.VerifySkillDisplayedBasedOnFilter(searchSkillData.title, SearchSkillsElement().Text);
        //}

        //private IWebElement SkillTitleinPage()
        //{
        //    return _driver.FindElement(SkillTitleBox);
        //}

        //public void EditShareSkill(string editedsubcategory, string editedcategory)
        //{
        //    // Implement the logic to edit a share skill
        //    ClickManageListingButton();
        //    ClickEditSkillButton();
        //   EditSubCategory(editedsubcategory, editedcategory);

        //}
        //public void SearchSkills()
        //    {
        //   SearchSkillsButton();

        //    // Implement the logic to search skills based on category
        //    // For example, you can navigate to the search page and enter the category in the search field
        //}

        //public void VerifySkillCreated()
        //{
        //    var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");
        //    //Click on Category 
        //    ClickCategoryFilterColumn();
        //    helpers.Wait(3000);
        //    //Verify Skill displayed
        //    shareSkillAssertions.verifySkillByCategory(data.VerifySkill.title, SkillTitleinPage().Text);
        //    //Click on Sub category
        //    ClickSubCategoryFilterColumn();
        //    helpers.Wait(3000);
        //    //Verify if Skill is displayed
        //    shareSkillAssertions.VerifySkillBySubCategory(data.VerifySkill.title, SkillTitleinPage().Text);
        //    // Implement the logic to verify if a skill is created
        //    // For example, you can check if the skill with the given title exists in the list of skills
        //    // Assert.That(ClickTitleColumn().Text, Is.EqualTo(data.VerifySkill.title));                                                                                                                                    

        //}
        //public void VerifySkillCategory(string category)
        //{
        //    ClickManageListingButton();
        //    var categoryElement = _driver.FindElement(Categorycolumn);
        //    if (categoryElement.Text.Equals(category, StringComparison.OrdinalIgnoreCase))
        //    {
        //        Console.WriteLine("Skill category matches the search criteria.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Skill category does not match the search criteria.");
        //    }
        //}


    }
}
