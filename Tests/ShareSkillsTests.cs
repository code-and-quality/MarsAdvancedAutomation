using MarsAdvancedAutomation.Assertions;
using MarsAdvancedAutomation.Base;
using MarsAdvancedAutomation.Helpers;
using MarsAdvancedAutomation.Models;
using MarsAdvancedAutomation.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MarsAdvancedAutomation.Tests
{

    public class ShareSkillsTests : BaseTest
    {
        private WaitHelper helpers;
        private LoginHelper loginHelper;
        private ShareSkillsPage shareSkills;
        private SkillHelper skillHelper;
        private ShareSkillAssertions shareSkillAssertions;

        [SetUp]
        public void SetupTest()
        {
            helpers = new WaitHelper(driver);
            loginHelper = new LoginHelper(driver);
            shareSkills = new ShareSkillsPage(driver);
            skillHelper = new SkillHelper(driver);
            shareSkillAssertions = new ShareSkillAssertions(driver, shareSkills);
            loginHelper.LoginAsValidUser();
            LoginAssertions.VerifySuccessfulLogin(driver);
        }

        [TearDown]
        public void TearDownTest()
        {
            //driver?.Quit();
            //driver?.Dispose();
        }

        [Test]
        public void VerifyCreateSkill()
        {
            ShareSkillData testData = SkillHelper.GetTestData();
            skillHelper.CreateSkill(testData.CreateSkills[0]);
            shareSkillAssertions.VerifySkillCreated(testData.CreateSkills[0].title);

            //Remove all created skills after the test
            shareSkills.ClickManageListingButton();
            skillHelper.DeleteSkill();
        }

        [Test]
        public void VerifySkillEdit()
        {
            ShareSkillData testData = SkillHelper.GetTestData();
            skillHelper.CreateSkill(testData.CreateSkills[0]);
            shareSkills.ManagelistingEditing();
            shareSkills.EditSubCategory(testData.EditSkill);
            shareSkillAssertions.VerifyEditedSkill(testData.EditSkill.editedcategory);
            shareSkills.ManagelistingEditing();
            shareSkills.VerifySubcategoryUpdated(testData.EditSkill);

            //Remove all created skills after the test
            shareSkills.ClickManageListingButton();
            skillHelper.DeleteSkill();
        }
        [Test]
        public void VerifySkillSearch()
        {
            ShareSkillData testData = SkillHelper.GetTestData();
            skillHelper.CreateSkill(testData.CreateSkills[0]);
            skillHelper.VerifySkillSearch(testData.SearchSkill);

            //Remove all created skills after the test
            shareSkills.ClickManageListingButton();
            skillHelper.DeleteSkill();
        }

        [Test]
        public void VerifyFilterSkillResults()
        {
            ShareSkillData testData = SkillHelper.GetTestData();
            skillHelper.CreateSkill(testData.CreateSkills[0]);
            skillHelper.VerifySkillSearch(testData.SearchSkill);
            skillHelper.VerifyFilterResults(testData.SearchSkill);

            //Remove all created skills after the test
            shareSkills.ClickManageListingButton();
            skillHelper.DeleteSkill();
        }
        [Test]
        public void VerifyDeleteSkill()
        {
            ShareSkillData testData = SkillHelper.GetTestData();
            skillHelper.CreateSkill(testData.CreateSkills[0]);
            skillHelper.DeleteSkill();
            shareSkillAssertions.VerifySkillDeleted();
        }
    }
}

