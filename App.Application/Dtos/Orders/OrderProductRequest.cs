using System;

namespace App.Application.Dtos.Orders
{
    public class OrderProductRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}

