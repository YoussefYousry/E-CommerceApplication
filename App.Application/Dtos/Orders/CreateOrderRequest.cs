using System;
using System.Collections.Generic;

namespace App.Application.Dtos.Orders
{
    public class CreateOrderRequest
    {
        public int CustomerId { get; set; }
        public List<OrderProductRequest> Products { get; set; } = new();
    }
}

