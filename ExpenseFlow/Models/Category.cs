using System.ComponentModel.DataAnnotations;

namespace ExpenseFlow.Models
{
    // One expense category (one row in the Categories table).
    // Used to fill the dropdown in the New Claim form.
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}