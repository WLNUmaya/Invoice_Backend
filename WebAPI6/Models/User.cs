using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI6.Models;

namespace WebAPI6.Models
{
    public class User
    {
        [Key]
        [Column("userID")] // Ensures the correct mapping
        public int UserID { get; set; }

        [Required]
        [StringLength(50)]
        [Column("userName")]
        public string UserName { get; set; }

        [Required]
        [StringLength(255)]
        [Column("userPassword")]
        public string Password { get; set; }

        [Required]
        [ForeignKey("Company")]
        [Column("companyID")]
        public int CompanyID { get; set; }

        [Required]
        [StringLength(100)]
        [Column("userEmail")]
        public string UserEmail { get; set; }


    }
}
