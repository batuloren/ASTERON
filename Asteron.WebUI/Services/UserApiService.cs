using Asteron.Shared.DTOs.Users;
using Asteron.Shared.Models.User;
using Asteron.Shared.Results;

namespace Asteron.WebUI.Services
{
    public class UserApiService(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient client = httpClientFactory.CreateClient("AsteronAPI");

        public async Task<DataResult<List<UsersListDTO>>> GetList()
        {
            var response = await client.GetFromJsonAsync<DataResult<List<UsersListDTO>>>("api/User/GetList");

            return response!;
        }

        public async Task<DataResult<GetUserByIdResponse>> GetById(Guid id)
        {
            var response = await client.GetFromJsonAsync<DataResult<GetUserByIdResponse>>($"api/User/Get/{id}");

            return response!;
        }

        public async Task<DataResult<Guid>> Add(UserCreateDTO req)
        {
            var response = await client.PostAsJsonAsync("api/User/Add", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }

        public async Task<DataResult<UserUpdateResponseDTO>> Update(Guid id ,UserUpdateDTO req)
        {
            var response = await client.PostAsJsonAsync($"api/User/Update/{id}", req);

            return (await response.Content.ReadFromJsonAsync<DataResult<UserUpdateResponseDTO>>())!;
        }

        public async Task<DataResult<Guid>> Delete(Guid id)
        {
            var response = await client.DeleteAsync($"api/User/Delete/{id}");

            return (await response.Content.ReadFromJsonAsync<DataResult<Guid>>())!;
        }
    }
}
