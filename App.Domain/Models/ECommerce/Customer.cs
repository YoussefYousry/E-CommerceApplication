using System.Collections.Generic;
using App.Domain.Models.Base;

namespace App.Domain.Models.ECommerce
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Phone { get; set; }

        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}

