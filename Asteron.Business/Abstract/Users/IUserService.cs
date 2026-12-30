using Asteron.Shared.DTOs.Users;
using Asteron.Shared.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.Users
{
    public interface IUserService
    {
        Task<DataResult<GetUserByIdResponse>> GetByIdAsync(GetUserByIdRequest req);

        Task<DataResult<List<UsersListDTO>>> GetListAsync();

        Task<DataResult<Guid>> Add(UserCreateDTO req);

        Task<DataResult<UserUpdateResponseDTO>> Update(UserUpdateDTO user, GetUserByIdRequest req);

        Task<DataResult<Guid>> Delete(GetUserByIdRequest req);

        Task<DataResult<Guid>> MakePassive(GetUserByIdRequest req);
    }
}
