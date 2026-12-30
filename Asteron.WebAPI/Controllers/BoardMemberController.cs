using Asteron.Business.Abstract.Boards;
using Asteron.Business.Concrete.Workspaces;
using Asteron.Shared.DTOs.BoardMembers;
using Asteron.Shared.Models.BoardMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asteron.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BoardMemberController(IBoardMemberService boardMemberService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<BoardMembersListDTO>>> GetAll()
        {
            return await boardMemberService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetBoardMembersByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetBoardMembersByIdRequest { id = id};
            if(req == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await boardMemberService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<BoardMembersCreateResponseDTO>> Add([FromBody] BoardMembersCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardMemberService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<BoardMembersUpdateResponseDTO>> Update([FromBody] BoardMembersUpdateDTO req, [FromRoute] Guid id)
        {
            var reqId = new GetBoardMembersByIdRequest { id = id };
            if (reqId == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await boardMemberService.Update(req, reqId);
        
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetBoardMembersByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz ID Formatı!");
            return await boardMemberService.Delete(req);
        }


        //YARDIMCI METHOD GETBYBOARDID

        [HttpGet("GetByBoardId/{id:guid}")]

        public async Task<DataResult<List<GetBoardMembersByBoardIdResponse> >> GetByBoardId([FromRoute] Guid id)
        {
            var req = new GetBoardMembersByBoardIdRequest { boardId = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardMemberService.GetListByBoardId(req);
        }

        [Authorize]
        [HttpGet("GetMyMemberships")]
        public async Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetMyMemberships()
        {
            return await boardMemberService.GetMyMembershipsAsync();
        }
    }
}
