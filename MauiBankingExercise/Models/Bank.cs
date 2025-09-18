using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class Bank
    {
        public int BankId { get; set; }
        public required string BankName { get; set; }
        public required string BankAddress { get; set; }
        public required string BranchCode { get; set; }
        public required string ContactPhoneNumber { get; set; }
        public required string ContactEmail { get; set; }
        public bool IsActive { get; set; }
        public required string OperatingHours { get; set; }

        // Navigation property (nullable for API deserialization)
        public ICollection<Customer>? Customers { get; set; }
    }
}
