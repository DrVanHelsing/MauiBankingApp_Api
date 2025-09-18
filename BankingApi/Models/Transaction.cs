using System.ComponentModel.DataAnnotations;

namespace BankingApi.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Foreign Keys
        [Required]
        public int AccountId { get; set; }
        
        [Required]
        public int TransactionTypeId { get; set; }

        // Navigation Properties - Made nullable for API operations
        public virtual Account? Account { get; set; }
        public virtual TransactionType? TransactionType { get; set; }
    }
}
