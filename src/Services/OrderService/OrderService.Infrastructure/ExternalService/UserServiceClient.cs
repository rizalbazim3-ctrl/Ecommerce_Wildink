using Microsoft.AspNetCore.Http;
using OrderService.Application.Dtos.Order;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.Services.OrderService;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace OrderService.Infrastructure.ExternalService
{

    public class UserServiceClient : IUserServiceClient
    {
        private readonly HttpClient _httpclient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserServiceClient(
            HttpClient httpclient,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpclient = httpclient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<UserSummaryDto>> GetUsersByIdsAsync(
            List<Guid> userIds)
        {
            try
            {
                if (userIds.Count == 0)
                    return new List<UserSummaryDto>();

                var token = _httpContextAccessor.HttpContext?
                    .Request.Headers["Authorization"].ToString();

                using var request = new HttpRequestMessage(
                    HttpMethod.Post, "api/Admin/users/batch");

                request.Content = JsonContent.Create(userIds);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.TryAddWithoutValidation(
                        "Authorization", token);
                }

                using var response = await _httpclient.SendAsync(request);

                response.EnsureSuccessStatusCode();

                return await response.Content
                    .ReadFromJsonAsync<List<UserSummaryDto>>()
                    ?? new List<UserSummaryDto>();
            }
            
            catch(HttpRequestException ex) when(
            ex.StatusCode == null || (int)ex.StatusCode >= 500)
            {
                throw new ExternalServiceException("UserService is unavailable.", ex);
            }

            catch (TimeoutRejectedException ex)
            {
                throw new ExternalServiceException(
                    "UserService request timed out.", ex);
            }

            catch (BrokenCircuitException ex)
            {
                throw new ExternalServiceException(
                    "UserService circuit is open.", ex);
            }
        }
    }
}

