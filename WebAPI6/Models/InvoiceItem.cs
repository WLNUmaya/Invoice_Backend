using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebAPI6.Models
{
    public class InvoiceItem
    {
        [Key]
        [Column("InvoiceItemID")] // Ensures the correct mapping
        public int InvoiceItemID { get; set; }

        [Required]
        [ForeignKey("Invoice")]
        [Column("invoiceNumber")]
        public string InvoiceNumber { get; set; }

     
    


        [Required]
        [StringLength(100)]
        [Column("productName")]
        public string ProductName { get; set; }

        [Required]
        [Column("unitPrice")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        public Invoice Invoice { get; set; }
    }
}
