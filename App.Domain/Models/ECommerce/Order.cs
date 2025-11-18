using System;
using System.Collections.Generic;
using App.Domain.Models.Base;

namespace App.Domain.Models.ECommerce
{
    public class Order : BaseEntity
    {
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = default!;
        public double TotalPrice { get; set; }

        public ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
    }
}

