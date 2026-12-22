using System.ComponentModel.DataAnnotations;

namespace ExpenseFlow.Models
{
    // A New Claim form that is not finished yet. It is kept in the session, not in the database.
    // Every field is optional text, because the member may close the form half filled.
    public class ClaimDraft
    {
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(20)]
        public string? Amount { get; set; }

        [StringLength(10)]
        public string? ExpenseDate { get; set; }    // "2026-12-22", as the date box sends it

        [StringLength(500)]
        public string? Description { get; set; }

        // True when nothing was filled in
        public bool IsEmpty() =>
            string.IsNullOrWhiteSpace(Title + Category + Amount + ExpenseDate + Description);
    }
}
