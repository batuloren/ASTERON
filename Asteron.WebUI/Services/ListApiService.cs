using Asteron.Shared.DTOs.Lists;
using Asteron.Shared.Models.Lists;
using Asteron.Shared.Results;

namespace Asteron.WebUI.Services
{
    public class ListApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client = httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<ListDetailDTO>>> GetAll()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<ListDetailDTO>>>("api/List/GetAll");

            return response!;
        }

        public async Task<DataResult<GetListByIdResponse>> GetById(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetListByIdResponse>>($"api/List/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<ListCreateResponseDTO>> Add(ListCreateDTO req)
        {
            var response = await client.PostAsJsonAsync("api/List/Add", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<ListCreateResponseDTO>>())!;
        }

        public async Task<DataResult<ListUpdateResponseDTO>> Update(Guid id , ListUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync($"api/List/Update/{id}", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<ListUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> Delete(Guid id)
        {
            var response = await client.DeleteAsync($"api/List/Delete/{id}");

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<Guid>> Archive(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<Guid>>($"api/List/Archive/{id}");

            return response!;
        }

        public async Task<DataResult<List<GetListsByBoardIdResponse>>> GetAllByBoardId(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetListsByBoardIdResponse>>>($"api/List/AllByBoardId/{id}");

            return response!;
        }
    }
}
