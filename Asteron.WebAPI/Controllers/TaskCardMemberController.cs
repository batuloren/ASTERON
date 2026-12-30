using Asteron.Business.Abstract.TaskCards;
using Asteron.Business.Concrete.TaskCards;
using Asteron.Shared.DTOs.TaskCardMembers;
using Asteron.Shared.Models.TaskCardMembers;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskCardMemberController(ITaskCardMemberService TaskCardMemberService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<TaskCardMembersListDTO>>> GetAll()
        {
           return await TaskCardMemberService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetTaskCardMembersByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetTaskCardMembersByIdRequest { Id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await TaskCardMemberService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<TaskCardMembersCreateResponseDTO>> Add([FromBody] TaskCardMembersCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await TaskCardMemberService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<TaskCardMembersUpdateResponseDTO>> Update([FromBody] TaskCardMembersUpdateDTO req, [FromRoute] Guid id)
        {
            var reqId = new GetTaskCardMembersByIdRequest { Id = id };
            if (reqId == null || req == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await TaskCardMemberService.Update(req, reqId);

        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetTaskCardMembersByIdRequest { Id = id};
            if (req == null) throw new ArgumentNullException("Geçersiz ID Formatı!");
            return await TaskCardMemberService.Delete(req);
        }


        //YARDIMCI METHOD GETBYTASKCARD

        [HttpGet("GetByTaskCardId/{id:guid}")]

        public async Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetByTaskCardId([FromRoute] Guid id)
        {
            var req = new GetTaskCardMembersByTaskCardIdRequest { taskCardId  = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await TaskCardMemberService.GetListByTaskCardId(req);
        }

        [Authorize]
        [HttpGet("GetMyMemberships")]
        public async Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetMyMemberships()
        {
            return await TaskCardMemberService.GetMyMembershipsAsync();
        }
    }

}
