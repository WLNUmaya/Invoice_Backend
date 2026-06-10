using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI6.Models
{
    public class InvoiceData
    {
        public string InvoiceNumber { get; set; }
        public string BaseInvoiceNumber { get; set; }
        public int BaseInvoiceNumberId { get; set; }

     
        public int UserID { get; set; }
        public int CompanyID { get; set; }
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
        public int ClientId { get; set; }  // Add this property

        public string ClientName { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; } // ✅ Add this field

        public decimal AdvanceAmount { get; set; } // Ensure this property exists

        public decimal RemainingBalance { get; set; }

        public string MobileNumber { get; set; }

        public string PendingStatus { get; set; } = "Pending";



        public List<InvoiceItemData> Items { get; set; } = new List<InvoiceItemData>();
    }
}
