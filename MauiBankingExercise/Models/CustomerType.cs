using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiBankingExercise.Models
{
    public class CustomerType
    {
        
        public int CustomerTypeId { get; set; }
        public required string Name { get; set; }

        // Navigation property (nullable for API deserialization)
        public ICollection<Customer>? Customers { get; set; }
    }

}

