using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class DivisionT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [Key]
        public int MyId { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Name { get; set; } = string.Empty;

    }
}