using System.Net.Http.Json;
using System.Text.Json;
using Asteron.Shared.DTOs.AuthDTOs;
using Asteron.Shared.Results;

namespace Asteron.WebUI.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("AsteronAPI");
        }

        public async Task<DataResult<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", request);
            var rawBody = await response.Content.ReadAsStringAsync();

            try
            {
                var parsed = JsonSerializer.Deserialize<DataResult<LoginResponse>>(
                    rawBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (parsed is not null)
                    return parsed;
            }
            catch
            {
            }

            return DataResult<LoginResponse>.Failure(
                string.IsNullOrWhiteSpace(rawBody) ? "Giriş başarısız." : rawBody);
        }

        public async Task<DataResult<Guid>> RegisterAsync(RegisterRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/Register", request);
            var rawBody = await response.Content.ReadAsStringAsync();

            try
            {
                var parsed = JsonSerializer.Deserialize<DataResult<Guid>>(
                    rawBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (parsed is not null)
                    return parsed;
            }
            catch
            {
            }

            return DataResult<Guid>.Failure(
                string.IsNullOrWhiteSpace(rawBody) ? "Kayıt başarısız." : rawBody);
        }
    }
}