using Asteron.Shared.DTOs.TaskCards;
using Asteron.Shared.Models.TaskCards;
using Asteron.Shared.Results;

namespace Asteron.WebUI.Services
{
    public class TaskCardApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client = httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<TaskCardListDTO>>> GetAll()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<TaskCardListDTO>>>("api/TaskCard/GetAll");

            return response!;
        }

        public async Task<DataResult<GetTaskCardByIdResponse>> GetById(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetTaskCardByIdResponse>>($"api/TaskCard/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<TaskCardCreateResponseDTO>> Add(TaskCardCreateDTO req)
        {
            var response = await client.PostAsJsonAsync("api/TaskCard/Add", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardCreateResponseDTO>>())!;
        }

        public async Task<DataResult<TaskCardUpdateResponseDTO>> Update(Guid id , TaskCardUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync($"api/TaskCard/Update/{id}", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> Delete(Guid id)
        {
            var response = await client.DeleteAsync($"api/TaskCard/Delete/{id}");

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }
        public async Task<DataResult<Guid>> Archive(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<Guid>>($"api/TaskCard/Archive/{id}");

            return response!;
        }

        public async Task<DataResult<List<GetTaskCardListByListIdResponse>>> GetAllByListId(Guid listId)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetTaskCardListByListIdResponse>>>($"api/TaskCard/AllByListId/{listId}");

            return response!;
        }
    }

}
