using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using usermanager.Models;

namespace usermanager.Services
{
    public class UniversityApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://universities.hipolabs.com/search";

        public UniversityApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
 
        public async Task<List<UniversityModel>> GetUniversitiesByCountryAsync(string country)
        {
            try
            {
                // Build the URL safely (e.g., http://universities.hipolabs.com/search?country=United+States)
                var requestUrl = $"{BaseUrl}?country={Uri.EscapeDataString(country)}";

                // Make the GET request
                var response = await _httpClient.GetAsync(requestUrl);

                // Ensure we got a 200 OK status code
                response.EnsureSuccessStatusCode();

                // Read the JSON string response
                var jsonString = await response.Content.ReadAsStringAsync();

                // Deserialize JSON directly into our C# List
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var universities = JsonSerializer.Deserialize<List<UniversityModel>>(jsonString, options);

                return universities ?? new List<UniversityModel>();
            }
            catch (HttpRequestException ex)
            {
                // In a real app, log this error using ILogger
                Console.WriteLine($"API Request failed: {ex.Message}");
                return new List<UniversityModel>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Deserialization failed: {ex.Message}");
                return new List<UniversityModel>();
            }
        }
    }
}
