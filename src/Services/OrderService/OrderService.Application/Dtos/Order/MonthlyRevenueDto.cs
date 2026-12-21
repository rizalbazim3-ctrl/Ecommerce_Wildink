using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Dtos.Order
{
    public class MonthlyRevenueDto
    {
        public int Month { get; set; }
        public decimal Revenue { get; set; }
    }
}
