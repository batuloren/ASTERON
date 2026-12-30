
using Asteron.Shared.Results;
using Asteron.Shared.DTOs.BoardTags;
using Asteron.Shared.Models.BoardTags;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class BoardTagApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<BoardTagsListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<BoardTagsListDTO>>>(
                "api/BoardTag/GetAll");

            return response!;
        }

        public async Task<DataResult<GetBoardTagsByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetBoardTagsByIdResponse>>(
                $"api/BoardTag/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<BoardTagsCreateResponseDTO>> AddAsync(
            BoardTagsCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/BoardTag/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<BoardTagsCreateResponseDTO>>())!;
        }

        public async Task<DataResult<BoardTagsUpdateResponseDTO>> UpdateAsync(
            Guid id, BoardTagsUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/BoardTag/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<BoardTagsUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/BoardTag/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetBoardTagsByNameResponse>>> GetByNameAsync(
            GetBoardTagsByNameRequest req)
        {
            var response = await client.PostAsJsonAsync(
                "api/BoardTag/GetByName", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<List<GetBoardTagsByNameResponse>>>())!;
        }
    }
}
