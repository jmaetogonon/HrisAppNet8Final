using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class SubPositionT
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string SubPosCode { get; set; } = string.Empty;

        public string Emp_VerifyId { get; set; } = string.Empty; //employee

        public string Status { get; set; } = string.Empty;
        public DateTime? ActiveDate { get; set; } //kanus a nagamit
        public DateTime? VacantDate { get; set; } //kanus a na vacant
        public DivisionT? Division { get; set; }
        [IsZeroValidation]
        public int DivisionId { get; set; }
        public DepartmentT? Department { get; set; }
        [IsZeroValidation]
        public int DepartmentId { get; set; }
        public int SectionId { get; set; }
        public AreaT? Area { get; set; }
        [IsZeroValidation]
        public int AreaId { get; set; }

        public DateTime? DateInactive { get; set; } //kanus a na deactive
        public DateTime? DateCreated { get; set; } = DateTime.Now; //when na create ang position

        public PositionT? Position { get; set; }
        [IsZeroValidation]
        public int PositionId { get; set; }

        public int ReportingToId { get; set; }
    }
}
