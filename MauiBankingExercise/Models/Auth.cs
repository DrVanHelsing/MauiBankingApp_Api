namespace MauiBankingExercise.Models
{

    public class Auth
    {
        public int AuthId { get; set; }
        public int CustomerId { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public int AuthTypeId { get; set; }

        // Navigation properties (nullable for API deserialization)
        public Customer? Customer { get; set; }
        public AuthType? AuthType { get; set; }
    }
}
