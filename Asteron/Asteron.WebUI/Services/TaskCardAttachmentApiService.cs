
using Asteron.Shared.Results;
using Asteron.Shared.DTOs.TaskCardAttachments;
using Asteron.Shared.Models.TaskCardAttachments;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class TaskCardAttachmentApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<TaskCardAttachmentsListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<TaskCardAttachmentsListDTO>>>(
                "api/TaskCardAttachment/GetAll");

            return response!;
        }

        public async Task<DataResult<GetTaskCardAttachmentsByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetTaskCardAttachmentsByIdResponse>>(
                $"api/TaskCardAttachment/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<TaskCardAttachmentsCreateResponseDTO>> AddAsync(
            TaskCardAttachmentsCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/TaskCardAttachment/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardAttachmentsCreateResponseDTO>>())!;
        }

        public async Task<DataResult<TaskCardAttachmentsUpdateResponseDTO>> UpdateAsync(
            Guid id, TaskCardAttachmentsUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/TaskCardAttachment/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardAttachmentsUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/TaskCardAttachment/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>> GetByTaskCardIdAsync(
            Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>>(
                $"api/TaskCardAttachment/GetByTaskCardId/{id}");

            return response!;
        }
    }
}
