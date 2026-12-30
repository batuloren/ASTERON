using Asteron.Shared.DTOs.Boards;
using Asteron.Shared.Models.Boards;
using Asteron.Shared.Results;

namespace Asteron.WebUI.Services
{
    public class BoardApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client = httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<BoardListDTO>>> GetAll()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<BoardListDTO>>>("api/Board/GetAll");

            return response!;
        }

        public async Task<DataResult<GetBoardByIdResponse>> GetById(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetBoardByIdResponse>>($"api/Board/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<BoardCreateResponseDTO>> Add(BoardCreateDTO req)
        {
            var response = await client.PostAsJsonAsync("api/Board/Add", req);

            var responseText = await response.Content.ReadAsStringAsync();

            Console.WriteLine("HTTP STATUS: " + response.StatusCode);
            Console.WriteLine("API RESPONSE: " + responseText);

            if (!response.IsSuccessStatusCode)
            {
                return DataResult<BoardCreateResponseDTO>.Failure(
                    $"API Hatası ({response.StatusCode}): {responseText}");
            }

            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<DataResult<BoardCreateResponseDTO>>(
                    responseText,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })!;
            }
            catch
            {
                return DataResult<BoardCreateResponseDTO>.Failure(
                    "API geçerli JSON döndürmedi: " + responseText);
            }
        }

        public async Task<DataResult<BoardUpdateResponseDTO>> Update(Guid id, BoardUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync($"api/Board/Update/{id}", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<BoardUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> Delete(Guid id)
        {
            var response = await client.DeleteAsync($"api/Board/Delete/{id}");

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<Guid>> Archive(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<Guid>>($"api/Board/Archive/{id}");

            return response!;
        }

        public async Task<DataResult<List<GetBoardsByWorkspaceIdResponse>>> GetAllByWSID(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetBoardsByWorkspaceIdResponse>>>($"api/Board/AllByWSID/{id}");

            return response!;
        }
    }
}
