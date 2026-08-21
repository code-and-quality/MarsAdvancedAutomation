using MarsAdvancedAutomation.Assertions;
using MarsAdvancedAutomation.Helpers;
using MarsAdvancedAutomation.Models;
using MarsAdvancedAutomation.Pages;
using OpenQA.Selenium;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MarsAdvancedAutomation.Helpers
{
    public class SkillHelper
    {
        private IWebDriver driver;
        private ShareSkillsPage shareSkillsPage;
        private ShareSkillAssertions shareSkillAssertions;
        private WaitHelper helpers;


        public SkillHelper(IWebDriver driver)
        {
            this.driver = driver;
            this.shareSkillsPage = new ShareSkillsPage(driver);
            this.shareSkillAssertions = new ShareSkillAssertions(driver, shareSkillsPage);
            this.helpers = new WaitHelper(driver);
        }

        public static ShareSkillData GetTestData()
        {
            var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");
            return data;
        }


        public void CreateSkill(CreateShareSkills skillData)
        {
            helpers.Wait(2000);
            shareSkillsPage.CreateShareSkill(
                skillData.title,
                skillData.description,
                skillData.category,
                skillData.subcategory,
                string.Join(",", skillData.tags),
                skillData.serviceType,
                skillData.locationType,
                skillData.skillTrade,
                string.Join(",", skillData.skillExchangeTag),
                skillData.active
            );
        }

        public void CreateMultipleSkill(int count)
        {
            helpers.Wait(2000);
            var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");

            // Ensure data.CreateSkills is not null and has enough items
            if (data.CreateSkills == null)
                throw new InvalidOperationException("Test data missing CreateSkills array in ShareSkillData.json.");

            for (int i = 0; i < count && i < data.CreateSkills.Count; i++)
            {
                helpers.Wait(2000);
                var item = data.CreateSkills[i];
                shareSkillsPage.CreateShareSkill(
                    item.title,
                    item.description,
                    item.category,
                    item.subcategory,
                    string.Join(",", item.tags),
                    item.serviceType,
                    item.locationType,
                    item.skillTrade,
                    string.Join(",", item.skillExchangeTag),
                    item.active
                );
            }
        }


        public void VerifySkillSearch(SearchSkillsbasedonCategory searchSkillData)
        {
            shareSkillsPage.SearchSkills(searchSkillData.title);
            shareSkillAssertions.VerifySkillListed(searchSkillData.title);
        }

        public void VerifyFilterResults(SearchSkillsbasedonCategory searchSkillData)
        {
            helpers.Wait(3000);
            shareSkillsPage.FilterBtn().Click();
            helpers.Wait(3000);
            shareSkillAssertions.VerifySkillDisplayedBasedOnFilter(searchSkillData.title);
        }

        public void DeleteSkill()
        {
            helpers.Wait(3000);
            shareSkillsPage.ClickDeleteButton();
            shareSkillsPage.ConfirmAlert();
            helpers.Wait(3000);

        }

        public void ClickandAcceptRequest()
        {
            shareSkillsPage.ClickRequestBtn();
            shareSkillsPage.ClickRequestYesButton();

        }

        //public void CreateMultipleSkills(int count)
        //{

        //    CreateMultipleSkill(count);

        //    //waitHelper.Wait(3000);
        //    //ClickSignOut();

        //}

        public void SendMultipleRequests(int count, List<CreateShareSkills> createSkillData)
        {
            for (int i = 0; i < count; i++)
            {
                var item = createSkillData[i];
                shareSkillsPage.SearchSkills(item.title);
                //waitHelper.Wait(2000);
                shareSkillsPage.ClickSkillTitle();
                //waitHelper.Wait(2000);
                shareSkillsPage.ClickRequestBtn();
                shareSkillsPage.ClickRequestYesButton();

            }

        }


        //public void VerifyifSkillCreated()
        //{

        //    var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");
        //    //shareSkillsPage.VerifySkillCreated(data.CreateSkill.title);
        //    shareSkillAssertions.VerifyShareSkillRecordCreatedSuccessfully(data.CreateSkill.title);
        //}

        //public void VerifySubcategoryUpdated(string editedsubcategory)
        //{
        //    var data = JsonReader.ReadJson<ShareSkillData>(@"TestData/ShareSkillData.json");
        //    shareSkillAssertions.VerifySkillEdited(data.EditSkill.editedsubcategory, shareSkillsPage.subCategoryDropdown());
        //}



    }

}
