using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Domain.Enums.OrderEnum
{
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Refunded
    }
}
