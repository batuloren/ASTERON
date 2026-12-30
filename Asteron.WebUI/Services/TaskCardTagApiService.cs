
using Asteron.Shared.Results;
using Asteron.Shared.DTOs.TaskCardTags;
using Asteron.Shared.Models.TaskCardTags;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class TaskCardTagApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<TaskCardTagsListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<TaskCardTagsListDTO>>>(
                "api/TaskCardTag/GetAll");

            return response!;
        }

        public async Task<DataResult<GetTaskCardTagsByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetTaskCardTagsByIdResponse>>(
                $"api/TaskCardTag/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<TaskCardTagsCreateResponseDTO>> AddAsync(
            TaskCardTagsCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/TaskCardTag/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardTagsCreateResponseDTO>>())!;
        }

        public async Task<DataResult<TaskCardTagsUpdateResponseDTO>> UpdateAsync(
            Guid id, TaskCardTagsUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/TaskCardTag/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardTagsUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/TaskCardTag/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetTaskCardTagsByNameResponse>>> GetByNameAsync(
            GetTaskCardTagsByNameRequest req)
        {
            var response = await client.PostAsJsonAsync(
                "api/TaskCardTag/GetByName", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<List<GetTaskCardTagsByNameResponse>>>())!;
        }
    }
}
