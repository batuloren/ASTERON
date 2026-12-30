
using Asteron.Shared.Results;
using Asteron.Shared.DTOs.WorkspaceMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class WorkspaceMemberApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<WorkspaceMembersListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<WorkspaceMembersListDTO>>>(
                "api/WorkspaceMember/GetList");

            return response!;
        }

        public async Task<DataResult<GetWorkspaceMembersByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetWorkspaceMembersByIdResponse>>(
                $"api/WorkspaceMember/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<WorkspaceMembersCreateResponseDTO>> AddAsync(
            WorkspaceMembersCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/WorkspaceMember/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<WorkspaceMembersCreateResponseDTO>>())!;
        }

        public async Task<DataResult<WorkspaceMembersUpdateResponseDTO>> UpdateAsync(
            Guid id, WorkspaceMembersUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/WorkspaceMember/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<WorkspaceMembersUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/WorkspaceMember/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>> GetByWorkspaceIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>>(
                $"api/WorkspaceMember/GetByWorkspaceId/{id}");

            return response!;
        }

        public async Task<DataResult<List<WorkspaceMembersListDTO>>> GetMyMembershipsAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<WorkspaceMembersListDTO>>>("api/WorkspaceMember/GetMyMemberships");
            return response!;
        }
    }
}
