using Asteron.Business.Abstract.Users;
using Asteron.Shared.DTOs.Users;
using Asteron.Shared.Models.User;
using Microsoft.AspNetCore.Mvc;
using Asteron.Shared.Results;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpGet("GetList")]
        public async Task <DataResult<List<UsersListDTO>>> GetList()
        {
            return await userService.GetListAsync();
        }

        [HttpGet("Get/{id:guid}")] 
        public async Task <DataResult<GetUserByIdResponse>> GetById([FromRoute]Guid id)
        {
            var req = new GetUserByIdRequest { userId = id };
            return await userService.GetByIdAsync(req);
        }

        [HttpPost("Add")]
        public async Task <DataResult<Guid>> Add([FromBody] UserCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await userService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task <DataResult<UserUpdateResponseDTO>> Update([FromBody] UserUpdateDTO req ,[FromRoute]Guid id)
        {
            var reqId = new GetUserByIdRequest { userId = id };
            if (reqId == null || req == null) throw new ArgumentNullException("Geçersiz format!");
            return await userService.Update(req,reqId);

        }

        [HttpGet("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetUserByIdRequest { userId = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await userService.Delete(req);
        }
    }
}
