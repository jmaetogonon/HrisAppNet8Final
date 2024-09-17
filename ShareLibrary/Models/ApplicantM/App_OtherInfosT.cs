using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.ApplicantM
{
    public class App_OtherInfosT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;

        public string SpecialAchievement1 { get; set; } = string.Empty;
        public DateTime? SpecialAchievementDate1 { get; set; }
        public string SpecialAchievement2 { get; set; } = string.Empty;
        public DateTime? SpecialAchievementDate2 { get; set; }
        public string SpecialAchievement3 { get; set; } = string.Empty;
        public DateTime? SpecialAchievementDate3 { get; set; }


        public string Membership1 { get; set; } = string.Empty;
        public string Membership2 { get; set; } = string.Empty;
        public string Membership3 { get; set; } = string.Empty;

        public string Skills1 { get; set; } = string.Empty;
        public string Skills2 { get; set; } = string.Empty;
        public string Lanugage1 { get; set; } = string.Empty;
        public string Lanugage2 { get; set; } = string.Empty;
        public string Sports1 { get; set; } = string.Empty;
        public string Sports2 { get; set; } = string.Empty;
        public string Hobbies1 { get; set; } = string.Empty;
        public string Hobbies2 { get; set; } = string.Empty;
        public string Talents1 { get; set; } = string.Empty;
        public string Talents2 { get; set; } = string.Empty;

        public string RelativesName1 { get; set; } = string.Empty;
        public string RelativesName2 { get; set; } = string.Empty;

        public string RefName1 { get; set; } = string.Empty;   
        public string RefRelation1 { get; set; } = string.Empty;
        public string RefAddress1 { get; set; } = string.Empty;
        public string RefNo1 { get; set; } = string.Empty;
        public string RefName2 { get; set; } = string.Empty;
        public string RefRelation2 { get; set; } = string.Empty;
        public string RefAddress2 { get; set; } = string.Empty;
        public string RefNo2 { get; set; } = string.Empty;
        public string RefName3 { get; set; } = string.Empty;
        public string RefRelation3 { get; set; } = string.Empty;
        public string RefAddress3 { get; set; } = string.Empty;
        public string RefNo3 { get; set; } = string.Empty; 

        public bool SD1 { get; set; } = false;
        public bool SDDetail1 { get; set; } = false;
        public bool SD2 { get; set; } = false;
        public bool SDDetail2 { get; set; } = false;
        public bool SD3 { get; set; } = false;
        public bool SDDetail3 { get; set; } = false;
        public bool SD4 { get; set; } = false;
        public bool SDDetail4 { get; set; } = false;
        public bool SD5 { get; set; } = false;
        public bool SDDetail5 { get; set; } = false;
        public bool SD6 { get; set; } = false;
        public bool SDDetail6 { get; set; } = false;
        public bool SD7 { get; set; } = false;
        public bool SDDetail7 { get; set; } = false;
        public bool SD8 { get; set; } = false;
        public bool SDDetail8 { get; set; } = false;
    }
}
