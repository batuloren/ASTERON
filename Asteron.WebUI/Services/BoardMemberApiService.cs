
using Asteron.Shared.DTOs.BoardMembers;
using Asteron.Shared.Models.BoardMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Results;
using System.Net.Http.Json;

namespace Asteron.WebUI.Services
{
    public class BoardMemberApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client =
            httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<BoardMembersListDTO>>> GetListAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<BoardMembersListDTO>>>(
                "api/BoardMember/GetAll");

            return response!;
        }

        public async Task<DataResult<GetBoardMembersByIdResponse>> GetByIdAsync(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetBoardMembersByIdResponse>>(
                $"api/BoardMember/GetById/{id}");

            return response!;
        }

        public async Task<DataResult<BoardMembersCreateResponseDTO>> AddAsync(
            BoardMembersCreateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                "api/BoardMember/Add", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<BoardMembersCreateResponseDTO>>())!;
        }

        public async Task<DataResult<BoardMembersUpdateResponseDTO>> UpdateAsync(
            Guid id, BoardMembersUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync(
                $"api/BoardMember/Update/{id}", req);

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<BoardMembersUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync(
                $"api/BoardMember/Delete/{id}");

            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetByBoardIdAsync(
            Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetBoardMembersByBoardIdResponse>>>(
                $"api/BoardMember/GetByBoardId/{id}");

            return response!;
        }

        public async Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetMyMembershipsAsync()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<GetBoardMembersByBoardIdResponse>>>("api/BoardMember/GetMyMemberships");
            return response!;
        }
    }
}
