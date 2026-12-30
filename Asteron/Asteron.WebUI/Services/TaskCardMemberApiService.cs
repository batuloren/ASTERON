
using Asteron.Shared.DTOs.TaskCardMembers;
using Asteron.Shared.Models.TaskCardMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Results;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class TaskCardMemberApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<TaskCardMembersListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<TaskCardMembersListDTO>>>(
                "api/TaskCardMember/GetAll");

            return response!;
        }

        public async Task<DataResult<GetTaskCardMembersByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetTaskCardMembersByIdResponse>>(
                $"api/TaskCardMember/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<TaskCardMembersCreateResponseDTO>> AddAsync(
            TaskCardMembersCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/TaskCardMember/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardMembersCreateResponseDTO>>())!;
        }

        public async Task<DataResult<TaskCardMembersUpdateResponseDTO>> UpdateAsync(
            Guid id, TaskCardMembersUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/TaskCardMember/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<TaskCardMembersUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/TaskCardMember/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetByTaskCardIdAsync(
            Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>>(
                $"api/TaskCardMember/GetByTaskCardId/{id}");

            return response!;
        }

        public async Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetMyMembershipsAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>>("api/TaskCardMember/GetMyMemberships");
            return response!;
        }
    }
}
