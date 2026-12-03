using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string CreaditCardNumber { get; set; } = null!;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
