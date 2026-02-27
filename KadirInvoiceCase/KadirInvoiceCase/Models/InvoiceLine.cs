using System;
using System.ComponentModel.DataAnnotations;

namespace KadirInvoiceCase.Models
{
    public class InvoiceLine
    {
        [Key]
        public int InvoiceLineId { get; set; } 
        public int InvoiceId { get; set; } 
        public string ItemName { get; set; } 
        public int Quantity { get; set; } 
        public decimal Price { get; set; } 
        public int UserId { get; set; }
        public DateTime RecordDate { get; set; }
    }
}