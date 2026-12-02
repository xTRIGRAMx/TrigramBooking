using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TrigramBooking.Console.Model;
using TrigramBooking.Share.DTOs;

namespace TrigramBooking.Console.Services
{
    internal class ApiService
    {
        private readonly HttpClient _client;
        public ApiService(HttpClient client)
        {
            _client = client;
        }

        public async Task<AuthDto?> LoginAsync(string email, string password)
        {
            var loginResponse = await _client.PostAsJsonAsync("auth/login", new LoginRequest
            {
                Email = email,
                Password = password
            });
            if (!loginResponse.IsSuccessStatusCode)
            {
                return null;
            }
            var authDto = await loginResponse.Content.ReadFromJsonAsync<AuthDto>();
            return authDto;
        }

        public async Task<ApiResponse<TResponse>>PostAsync<TRequest,TResponse>(string url, TRequest request)
        {
            try
            {
                using var response = await _client.PostAsJsonAsync(url, request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return ApiResponse<TResponse>.Failed(response.StatusCode, errorContent);
                }
                var result = await response.Content.ReadFromJsonAsync<TResponse>();

                return ApiResponse<TResponse>.Successful(result, response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                return HandleNetworkError<TResponse>(ex);
            }
        }

        public async Task<ApiResponse<TResponse>?> PutAsync<TRequest,TResponse>(string url, TRequest request)
        {
            try
            {
                var response = await _client.PutAsJsonAsync(url, request);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return ApiResponse<TResponse>.Failed(response.StatusCode, errorContent);
                }

                var result = await response.Content.ReadFromJsonAsync<TResponse>();
                return ApiResponse<TResponse>.Successful(result, response.StatusCode);
            }
            catch(HttpRequestException ex)
            {
                return HandleNetworkError<TResponse>(ex);
            }
        }

        public async Task<ApiResponse<T>?> GetAsync<T>(string url)
        {
            try
            {
                var response = await _client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return ApiResponse<T>.Failed(response.StatusCode, errorContent);
                }

                var result = await response.Content.ReadFromJsonAsync<T>();
                return ApiResponse<T>.Successful(result, response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                return HandleNetworkError<T>(ex);
            }
        }

        public async Task<ApiResponse<List<BookingDto>>?> GetBookingsAsync(
            int? userId = null,
            int? resourceId = null,
            DateTime? startDateUtc = null,
            DateTime? endDateUtc = null
            )
        {
            try
            {
                var queryParams = new Dictionary<string, string>();
                if (userId.HasValue)
                    queryParams.Add("userId", userId.Value.ToString());
                if (resourceId.HasValue)
                    queryParams.Add("resourceId", resourceId.Value.ToString());
                if (startDateUtc.HasValue)
                    queryParams.Add("startDateUtc", startDateUtc.Value.ToString("o"));
                if (endDateUtc.HasValue)
                    queryParams.Add("endDateUtc", endDateUtc.Value.ToString("o"));

                string queryString = QueryHelpers.AddQueryString("bookings", queryParams);

                var response = await _client.GetAsync(queryString);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return ApiResponse<List<BookingDto>>.Failed(response.StatusCode, errorContent);
                }

                var result = await response.Content.ReadFromJsonAsync<List<BookingDto>>();
                return ApiResponse<List<BookingDto>>.Successful(result, response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                return HandleNetworkError<List<BookingDto>>(ex);
            }

        }

        public async Task<ApiResponse<bool>> DeleteAsync(string url)
        {
            try
            {
                var response = await _client.DeleteAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return ApiResponse<bool>.Failed(response.StatusCode, errorContent);
                }
                return ApiResponse<bool>.Successful(true, response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                return HandleNetworkError<bool>(ex);
            }

        }

        public async Task<ApiResponse<bool>> PatchAsync(string endpoint)
        {
            try
            {
                using var response = await _client.PatchAsync(
                endpoint,
                null);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return ApiResponse<bool>.Failed(response.StatusCode, errorContent);
                }
                return ApiResponse<bool>.Successful(true, response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                return HandleNetworkError<bool>(ex);
            }

        }

        private ApiResponse<T> HandleNetworkError<T>(HttpRequestException ex)
        {
            return ApiResponse<T>.NetworkError();
        }
    }
}
