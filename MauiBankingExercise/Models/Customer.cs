using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required string PhysicalAddress { get; set; }
        public required string IdentityNumber { get; set; }
        public int GenderTypeId { get; set; }
        public int RaceTypeId { get; set; }
        public required string Nationality { get; set; }
        public int MaritalStatusId { get; set; }
        public int EmploymentStatusId { get; set; }
        public int BankId { get; set; }
        public int CustomerTypeId { get; set; }

        // Navigation properties (nullable for API deserialization)
        public Bank? Bank { get; set; }
        public CustomerType? CustomerType { get; set; }
        public ICollection<Account>? Accounts { get; set; }
        public ICollection<Auth>? Auths { get; set; }
        public ICollection<Asset>? Assets { get; set; }
    }
}
