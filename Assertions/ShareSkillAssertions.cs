using MarsAdvancedAutomation.Helpers;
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
    public class ShareSkillAssertions
    {
        private readonly IWebDriver driver;
        private readonly ShareSkillsPage shareSkillsPage;

        public ShareSkillAssertions(IWebDriver driver, ShareSkillsPage shareSkillsPage)
        {
            this.driver = driver ?? throw new ArgumentNullException(nameof(driver));
            this.shareSkillsPage = shareSkillsPage ?? throw new ArgumentNullException(nameof(shareSkillsPage));
        }

        public void VerifyShareSkillRecordCreatedSuccessfully(string title)
        {
            Thread.Sleep(2000);
            Assert.That(shareSkillsPage.SearchSkillsElement().Text, Is.EqualTo(title));
        }

        public void VerifySkillCreated(string expectedTitle)
        {
            Assert.That(shareSkillsPage.ManageListingTitleColumn().Text, Is.EqualTo(expectedTitle));
        }

        public void VerifySkillListed(string expectedSkillTitle)
        {
            //shareSkillsPage.SearchSkills();
            Assert.That(shareSkillsPage.SearchSkillsElement().Text, Is.EqualTo(expectedSkillTitle));
        }
        public void VerifyEditedSkill(string expectedsubcategory)
        {

            Assert.That(shareSkillsPage.ManageListingcolumnverify().Text, Is.EqualTo(expectedsubcategory));
        }

        public void VerifySkillEdited(string editedsubcategory, SelectElement subCategoryDropdown)
        {
            Assert.That(editedsubcategory, Is.EqualTo(subCategoryDropdown.SelectedOption.Text));
        }

        public void VerifySkillDisplayedBasedOnFilter(string expectedTitle)
        {
            Assert.That(shareSkillsPage.SearchSkillsElement().Text, Is.EqualTo(expectedTitle));
        }

        public void VerifySkillDeleted()
        {
            Assert.That(shareSkillsPage.NoSkillsMessage().Text, Is.EqualTo("You do not have any service listings!"));
        }

        //public void verifySkillByCategory(string expectedTitle, string actualTitle)
        //{
        //    Assert.That(actualTitle, Is.EqualTo(expectedTitle));
        //}

        //public void VerifySkillBySubCategory(string expectedTitle, string actualTitle)
        //{
        //    Assert.That(actualTitle, Is.EqualTo(expectedTitle));
        //}
    }
}