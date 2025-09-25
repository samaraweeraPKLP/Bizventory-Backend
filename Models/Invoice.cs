using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIMS.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string InvoiceNo { get; set; }

        public string CustomerDetails { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal Payment { get; set; }
        public decimal Balance { get; set; }

        public List<InvoiceItem> Items { get; set; }
    }
}
