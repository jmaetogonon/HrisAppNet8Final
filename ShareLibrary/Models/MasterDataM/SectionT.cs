using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class SectionT
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Name { get; set; } = string.Empty;

        public DivisionT? Division { get; set; }
        [IsZeroValidation]
        public int DivisionId { get; set; } //Fk

        public DepartmentT? Department { get; set; }
        [IsZeroValidation]
        public int DepartmentId { get; set; } //Fk
    }
}
