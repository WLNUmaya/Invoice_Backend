

/*using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI6.Models
{
    public class Invoice
    {
        [Key]
        [StringLength(30)]
        [Column("InvoiceNumber")]
        public string InvoiceNumber { get; set; }

        [Required]
        [ForeignKey("User")]
        [Column("userID")]
        public int UserID { get; set; }

        [Required]
        [ForeignKey("Company")]
        [Column("companyID")]
        public int CompanyID { get; set; }

        [Required]
        [Column("Total")]
        public decimal Total { get; set; }

        [Required]
        [Column("date")]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(100)]
        [Column("clientName")]
        public string ClientName { get; set; }

        [Required]
        [Column("tax")]
        public decimal Tax { get; set; }

        [Required]
        [Column("discount")]
        public decimal Discount { get; set; }

        public User User { get; set; }
        public Company Company { get; set; }
        public ICollection<InvoiceItem> Items { get; set; }


        // ✅ Add this line
        [Column("paidAmount")]
        public decimal PaidAmount { get; set; }

        [Column("advanceAmount")]
        public decimal AdvanceAmount { get; set; } // Ensure this property exists

        [Column("remainingAmount")]
        public decimal RemainingBalance { get; set; }

        // New Mobile Number field
        [StringLength(15)]
        [Column("mobileNumber")]
        public string MobileNumber { get; set; }

    }
}*/


using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebAPI6.Models;

public class Invoice
{
    [Key]
    [StringLength(30)]
    [Column("InvoiceNumber")]
    public string InvoiceNumber { get; set; }

    public string BaseInvoiceNumber { get; set; }



    public int BaseInvoiceNumberId { get; set; }

    [Required]
    [ForeignKey("User")]
    [Column("userID")]
    public int UserID { get; set; }

    [Required]
    [ForeignKey("Company")]
    [Column("companyID")]
    public int CompanyID { get; set; }

    [Required]
    [Column("Total")]
    public decimal Total { get; set; }

    [Required]
    [Column("date")]
    public DateTime Date { get; set; }

    [Required]
    [ForeignKey("Client")] // Reference to Client model
    [Column("clientId")]
    public int ClientId { get; set; }

    [Required]
    [Column("tax")]
    public decimal Tax { get; set; }

    [Required]
    [Column("discount")]
    public decimal Discount { get; set; }

    public User User { get; set; }
    public Company Company { get; set; }
    public ICollection<InvoiceItem> Items { get; set; }

    // Navigation property for Client
    public Client Client { get; set; }

    [Column("paidAmount")]
    public decimal PaidAmount { get; set; }

    [Column("advanceAmount")]
    public decimal AdvanceAmount { get; set; }

    [Column("remainingAmount")]
    public decimal RemainingBalance { get; set; }

    [Column("pendingStatus")]
    public string PendingStatus { get; set; } = "Pending";
}

