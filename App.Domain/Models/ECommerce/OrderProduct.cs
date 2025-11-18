using System;
using App.Domain.Models.Base;

namespace App.Domain.Models.ECommerce
{
    public class OrderProduct : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order? Order { get; set; }

        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }
}

