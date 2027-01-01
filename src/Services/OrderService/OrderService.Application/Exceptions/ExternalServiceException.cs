using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Exceptions
{
    public class ExternalServiceException : Exception
    {
        public ExternalServiceException(string message,Exception innerException) 
            : base(message,innerException){

        }
    }
}
