using System.Collections.Generic;

namespace MauiBankingExercise.Models
{
    public class AssetType
    {
        public int AssetTypeId { get; set; }
        public required string Name { get; set; }

        // Navigation property (nullable for API deserialization)
        public ICollection<Asset>? Assets { get; set; }
    }
}
