using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TrigramBooking.Console.Model
{
    public class ApiResponse<T>
    {
        public bool Success { get; private set; }

        public T? Data { get; private set; }

        public HttpStatusCode? StatusCode { get; private set; }

        public string? ErrorMessage { get; private set; }
        public bool IsNetworkError { get; private set; }


        private ApiResponse() { }

        public static ApiResponse<T> Successful(T data, HttpStatusCode statusCode)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                StatusCode = statusCode,
            };
        }

        public static ApiResponse<T> Failed(HttpStatusCode code, string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                StatusCode = code,
                ErrorMessage = message
            };
        }

        public static ApiResponse<T> NetworkError()
        {
            return new ApiResponse<T>
            {
                Success = false,
                IsNetworkError = true,
                ErrorMessage = "Can't reach the server. Is the API running?"
            };
        }
    }
}
