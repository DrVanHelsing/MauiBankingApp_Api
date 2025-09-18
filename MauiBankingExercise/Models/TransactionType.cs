using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class TransactionType
    {
        public int TransactionTypeId { get; set; }
        public required string Name { get; set; }

        // Navigation property (nullable for API deserialization)
        public ICollection<Transaction>? Transactions { get; set; }
    }
}
