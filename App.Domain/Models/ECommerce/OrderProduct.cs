using App.Domain.Models.Base;

namespace App.Domain.Models.ECommerce
{
    public class OrderProduct : BaseEntity
    {
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }
}

