using Asteron.Business.Abstract.Workspaces;
using Asteron.Business.Concrete.Workspaces;
using Asteron.Shared.DTOs.WorkspaceMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Models.Workspaces;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asteron.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WorkspaceMemberController(IWorkspaceMemberService workspaceMemberService) : ControllerBase
    {
        [HttpGet("GetList")]
        public async Task<DataResult<List<WorkspaceMembersListDTO>>> GetAll() 
        { 
            return await workspaceMemberService.GetList(); 
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetWorkspaceMembersByIdResponse>> GetById([FromRoute]Guid id)
        {
            var req = new GetWorkspaceMembersByIdRequest { Id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceMemberService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<WorkspaceMembersCreateResponseDTO>> Add([FromBody] WorkspaceMembersCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceMemberService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<WorkspaceMembersUpdateResponseDTO>> Update([FromBody]WorkspaceMembersUpdateDTO req , [FromRoute] Guid id)
        {
            var reqId = new GetWorkspaceMembersByIdRequest { Id = id};
            if (req == null || reqId == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceMemberService.Update(req,reqId);
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetWorkspaceMembersByIdRequest { Id = id};
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceMemberService.Delete(req);
        }

        //YARDIMCI METHODLAR 

        [HttpGet("GetByWorkspaceId/{id:guid}")]
        public async Task<DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>> GetByWorkspaceId([FromRoute] Guid id)
        {
            var req = new GetWorkspaceMembersByWorkspaceIdRequest { workspaceId = id };
            if (req == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await workspaceMemberService.GetListByWorkspaceId(req);
 
        }

        [Authorize]
        [HttpGet("GetMyMemberships")]
        public async Task<DataResult<List<WorkspaceMembersListDTO>>>GetMyMemberships()
        {
            return await workspaceMemberService.GetMyMembershipsAsync();
        }
    }
}
