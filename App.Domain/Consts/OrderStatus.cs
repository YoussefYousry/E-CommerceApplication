using System.Collections.Generic;
using System.Linq;

namespace App.Domain.Consts
{
    public static class OrderStatus
    {
        public const string Pending = "Pending";
        public const string Delivered = "Delivered";

        public static readonly IReadOnlyCollection<string> All = new[]
        {
            Pending,
            Delivered
        };

        public static bool IsValid(string status) => All.Contains(status);
    }
}

