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
        public string Language1 { get; set; } = string.Empty;
        public string Language2 { get; set; } = string.Empty;
        public string Sports1 { get; set; } = string.Empty;
        public string Sports2 { get; set; } = string.Empty;
        public string Hobbies1 { get; set; } = string.Empty;
        public string Hobbies2 { get; set; } = string.Empty;
        public string Talents1 { get; set; } = string.Empty;
        public string Talents2 { get; set; } = string.Empty;

        public string RelativesName1 { get; set; } = string.Empty;
        public string RelativesName2 { get; set; } = string.Empty;

        public string RefName1 { get; set; } = string.Empty;   
        public string RefCompany1 { get; set; } = string.Empty;
        public string RefPosition1 { get; set; } = string.Empty;
        public string RefEmail1 { get; set; } = string.Empty;
        public string RefNo1 { get; set; } = string.Empty;
        public string RefName2 { get; set; } = string.Empty;
        public string RefCompany2 { get; set; } = string.Empty;
        public string RefPosition2 { get; set; } = string.Empty;
        public string RefEmail2 { get; set; } = string.Empty;
        public string RefNo2 { get; set; } = string.Empty;
        public string RefName3 { get; set; } = string.Empty;
        public string RefCompany3 { get; set; } = string.Empty;
        public string RefPosition3 { get; set; } = string.Empty;
        public string RefEmail3 { get; set; } = string.Empty;
        public string RefNo3 { get; set; } = string.Empty; 

        public bool SD1 { get; set; } = false;
        public string SDDetail1 { get; set; } = string.Empty;
        public bool SD2 { get; set; } = false;
        public string SDDetail2 { get; set; } = string.Empty;
        public bool SD3 { get; set; } = false;
        public string SDDetail3 { get; set; } = string.Empty;
        public bool SD4 { get; set; } = false;
        public string SDDetail4 { get; set; } = string.Empty;
        public bool SD5 { get; set; } = false;
        public string SDDetail5 { get; set; } = string.Empty;
        public bool SD6 { get; set; } = false;
        public string SDDetail6 { get; set; } = string.Empty;
        public bool SD7 { get; set; } = false;
        public string SDDetail7 { get; set; } = string.Empty;
        public bool SD8 { get; set; } = false;
        public string SDDetail8 { get; set; } = string.Empty;


        public bool IsAuthorized { get; set; } = false;
    }
}
