using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }

        [Required]
        public string ItemId { get; set; }

        [Required]
        public string ItemName { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        [Required]
        public int Quantity { get; set; }

        // Foreign key
        [ForeignKey("Invoice")]
        public int InvoiceId { get; set; }

        public Invoice? Invoice { get; set; } // Make nullable

    }
}
