using Asteron.Shared.Results;
using Asteron.Shared.DTOs.Workspaces;
using Asteron.Shared.Models.Workspaces;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class WorkspaceApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client = httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<WorkspaceListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<WorkspaceListDTO>>>("api/Workspace/GetList");
            return response!;
        }

        public async Task<DataResult<GetWorkspaceByIdResponse>> GetById(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetWorkspaceByIdResponse>>($"api/Workspace/GetById/{id}");
            return response!;
        }

        public async Task<DataResult<WorkspacesCreateResponseDTO>> Add(WorkspaceCreateDTO req)
        {
            var response = await client.PostAsJsonAsync("api/Workspace/Add", req);
            return (await response.Content.ReadFromJsonAsync<DataResult<WorkspacesCreateResponseDTO>>())!;
        }

        public async Task <DataResult<WorkspacesUpdateResponseDTO>> Update(Guid id , WorkspaceUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync($"api/Workspace/Update/{id}", req);
            return (await response.Content.ReadFromJsonAsync<DataResult<WorkspacesUpdateResponseDTO>>())!;
        }
        public async Task<DataResult<Guid>> Delete(Guid id)
        {
            var response = await client.DeleteAsync($"api/Workspace/Delete/{id}");
            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<Guid>> Archive(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<Guid>>($"api/Workspace/Archive/{id}");

            return response!;
        }
        public async Task<DataResult<List<GetWorkspacesByUserIdResponse>>> GetUserWorkspacesAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetWorkspacesByUserIdResponse>>>("api/Workspace/GetUserWorkspacesAsync");
            return response!;
        }

        public async Task<DataResult<List<WorkspaceListDTO>>> GetUserWorkspaces()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<WorkspaceListDTO>>>("api/Workspace/GetCurrentUserWorkspaces");
            return response!;
        }

        public async Task<DataResult<List<WorkspaceListDTO>>> GetSharedWorkspaces()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<WorkspaceListDTO>>>("api/Workspace/GetSharedWorkspaces");
            return response!;
        }
    }
}
