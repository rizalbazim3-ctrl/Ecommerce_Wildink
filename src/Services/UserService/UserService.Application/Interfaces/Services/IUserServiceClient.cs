using System;
using System.Collections.Generic;
using System.Text;
using UserService.Application.Dtos.Admin;

namespace UserService.Application.Interfaces.Services
{
    public interface IUserServiceClient
    {
        Task<List<UserSummaryDto>> GetUsersByIdsAsync(List<Guid> userIds);
    }
}
