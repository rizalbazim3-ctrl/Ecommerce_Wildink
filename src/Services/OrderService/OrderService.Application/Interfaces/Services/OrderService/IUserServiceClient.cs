using OrderService.Application.Dtos.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.Services.OrderService
{
    public interface IUserServiceClient
    {
        Task<List<UserSummaryDto>> GetUsersByIdsAsync(List<Guid> userIds);
    }
}
