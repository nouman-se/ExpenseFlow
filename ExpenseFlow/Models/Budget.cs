using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseFlow.Models
{
    // The organization's budget set by the treasurer (one row in the Budgets table).
    public class Budget
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;   // e.g. "Society Budget 2026-27"

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Remaining budget is NOT stored here: it is calculated as
        // TotalAmount - (sum of Approved claims) whenever a dashboard loads.
    }
}