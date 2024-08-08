using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ShareLibrary.Models.ValidationsJm;

namespace ShareLibrary.Models.MasterDataM
{
    public class DepartmentT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public int MyId { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Name { get; set; } = string.Empty;

        public DivisionT? Division { get; set; }
        public int? DivisionId { get; set; } //FK
    }
}