using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI6.Models
{
    public class Company
    {
        [Key]
        [Column("companyID")] // Ensures the correct mapping
        public int CompanyID { get; set; }

        [Required]
        [StringLength(100)]
        [Column("companyName")]
        public string CompanyName { get; set; }

        [Required]
        [StringLength(255)]
        [Column("companyAddress")]
        public string CompanyAddress { get; set; }

        [Required]
        [StringLength(15)]
        [Column("companyContactNumber")]
        public string CompanyContactNumber { get; set; }
    }
}

