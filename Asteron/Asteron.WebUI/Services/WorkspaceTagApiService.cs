
using Asteron.Shared.Results;
using Asteron.Shared.DTOs.WorkspaceTags;
using Asteron.Shared.Models.WorkspaceTags;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class WorkspaceTagApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<WorkspaceTagsListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<WorkspaceTagsListDTO>>>(
                "api/WorkspaceTag/GetAll");

            return response!;
        }

        public async Task<DataResult<GetWorkspaceTagsByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetWorkspaceTagsByIdResponse>>(
                $"api/WorkspaceTag/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<WorkspaceTagsCreateResponseDTO>> AddAsync(
            WorkspaceTagsCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/WorkspaceTag/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<WorkspaceTagsCreateResponseDTO>>())!;
        }

        public async Task<DataResult<WorkspaceTagsUpdateResponseDTO>> UpdateAsync(
            Guid id, WorkspaceTagsUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/WorkspaceTag/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<WorkspaceTagsUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/WorkspaceTag/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetWorkspaceTagsByNameResponse>>> GetByNameAsync(
            GetWorkspaceTagsByNameRequest req)
        {
            var response = await client.PostAsJsonAsync(
                "api/WorkspaceTag/GetByName", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<List<GetWorkspaceTagsByNameResponse>>>())!;
        }
    }
}
