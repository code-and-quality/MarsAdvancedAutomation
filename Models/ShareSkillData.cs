namespace MarsAdvancedAutomation.Models
{
    public class ShareSkillData
    {
        public List<CreateShareSkills> CreateSkills { get; set; }
        public EditShareSkills EditSkill { get; set; }
        public SearchSkillsbasedonCategory SearchSkill { get; set; }
    }

    public class CreateShareSkills
    {
        public string title { get; set; }
        public string description { get; set; }
        public string category { get; set; }
        public string subcategory { get; set; }
        public List<string> tags { get; set; }
        public string serviceType { get; set; }
        public string locationType { get; set; }
        public string skillTrade { get; set; }
        public List<string> skillExchangeTag { get; set; }
        public string active { get; set; }


    }
    public class EditShareSkills
    {
        public string editedsubcategory { get; set; }
        public string editedcategory { get; set; }
    }
    public class SearchSkillsbasedonCategory
    {
        public string title { get; set; }
    }

}
