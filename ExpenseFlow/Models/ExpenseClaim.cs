using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseFlow.Models
{
    // The three states a claim can be in.
    // An enum is stored in the database as a number (0, 1, 2).
    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected
    }

    // One expense claim submitted by a member (one row in the ExpenseClaims table).
    public class ExpenseClaim
    {
        public int Id { get; set; }                     // Primary key, auto-numbered

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]            // Money: exact decimal, never float
        public decimal Amount { get; set; }

        [DataType(DataType.Date)]
        public DateTime ExpenseDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        [StringLength(300)]
        public string? ReviewNote { get; set; }         // e.g. the rejection reason

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        // Who submitted it: a foreign key to the AspNetUsers table
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }      // Navigation property

        // Display ID like D1's "EF-101" (calculated, not stored)
        [NotMapped]
        public string DisplayId => $"EF-{100 + Id}";
    }
}