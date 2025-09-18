using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class AccountType
    {
        public int AccountTypeId { get; set; }
        public required string Name { get; set; }

        // Navigation property (nullable for API deserialization)
        public ICollection<Account>? Accounts { get; set; }
    }
}
