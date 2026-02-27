using System;
using System.ComponentModel.DataAnnotations;

namespace KadirInvoiceCase.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; } 
        public int CustomerId { get; set; } 
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; } 
        public decimal TotalAmount { get; set; } 
        public int UserId { get; set; } 
        public DateTime RecordDate { get; set; } 
    }
}