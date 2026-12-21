using System;
using System.Collections.Generic;
using System.Text;

namespace UserService.Application.Exceptions
{
    public class RefreshTokenConcurrencyException : Exception
    {
        public RefreshTokenConcurrencyException(string message) : base(message)
        {

        }
    }
}
