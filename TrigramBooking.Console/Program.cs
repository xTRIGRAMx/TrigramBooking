using System;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TrigramBooking.Console.Services;
using TrigramBooking.Share.DTOs;

namespace TrigramBooking.Console
{
    internal class Program
    {
        public const string url = "https://localhost:7260/api/";
        public static readonly HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri(url),    
        };
        // Create an instance of ApiService with the HttpClient

        static async Task Main(string[] args)
        {
            ApiService apiService = new ApiService(client);

            var loginResponse = await client.PostAsJsonAsync<LoginRequest>("auth/login", new LoginRequest 
            {
                Email = "x@gmail.com",
                Password = "string"
            });
            
            //could be null
            AuthDto? authDto = await loginResponse.Content.ReadFromJsonAsync<AuthDto>();
            // This is the JWT you received after logging in.

            // Attach the JWT to the Authorization header.
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", authDto.Token);

            //get all bookings
            var getBooking = await apiService.GetAsync<BookingDto>("bookings/1");
            var createResource = await apiService.PostAsync<CreateResourceRequest, ResourceDto>("resources",
                
                new CreateResourceRequest {
                    Name = "HiddenSand",
                    Capacity = 100,
                    Category = "category",
                    Description = "description",
                    IsActive = true,
                });

            //var cancelBookingResponse = await client.PutAsJsonAsync("bookings/1001/cancel", new { });
            System.Console.WriteLine("Hello World");
        }
    }
}
