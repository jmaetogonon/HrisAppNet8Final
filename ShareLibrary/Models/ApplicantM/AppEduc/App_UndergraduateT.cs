using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShareLibrary.Models.ApplicantM.AppEduc
{
    public class App_UndergraduateT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        //college
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;
        public string UGSchoolName { get; set; } = string.Empty;
        public string UGSchoolLoc { get; set; } = string.Empty;
        public string UGAward { get; set; } = string.Empty;
        public string UGSchoolYear { get; set; } = string.Empty;
        public string UGCourse { get; set; } = string.Empty;
    }
}
