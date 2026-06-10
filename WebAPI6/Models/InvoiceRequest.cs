using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebAPI6.Models
{
    public class InvoiceRequest
    {
        public InvoiceData InvoiceData { get; set; }
        public List<InvoiceItemData> InvoiceItem { get; set; }
    }
}
