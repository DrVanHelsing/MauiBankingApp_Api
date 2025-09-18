using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class AuthType
    {
        public int AuthTypeId { get; set; }
        public required string Name { get; set; }

        // Navigation property (nullable for API deserialization)
        public ICollection<Auth>? Auths { get; set; }
    }
}
