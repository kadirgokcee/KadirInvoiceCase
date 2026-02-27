using System;
using System.ComponentModel.DataAnnotations;

namespace KadirInvoiceCase.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public string TaxNumber { get; set; } 
        public string Title { get; set; } 
        public string Address { get; set; }
        public string EMail { get; set; } 
        public int UserId { get; set; }
        public DateTime RecordDate { get; set; } 
    }
}