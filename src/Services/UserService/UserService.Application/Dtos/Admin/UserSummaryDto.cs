using System;
using System.Collections.Generic;
using System.Text;

namespace UserService.Application.Dtos.Admin
{
    public class UserSummaryDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
