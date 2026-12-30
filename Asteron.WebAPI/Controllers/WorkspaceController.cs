using Asteron.Business.Abstract.Workspaces;
using Asteron.Business.Concrete.Boards;
using Asteron.Business.Concrete.Workspaces;
using Asteron.Shared.DTOs.Workspaces;
using Asteron.Shared.Models.Boards;
using Asteron.Shared.Models.Workspaces;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asteron.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WorkspaceController(IWorkspaceService workspaceService) : ControllerBase
    {
        [HttpGet("GetList")]
        public async Task<DataResult<List<WorkspaceListDTO>>> GetAll()
        {
            return await workspaceService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetWorkspaceByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetWorkspaceByIdRequest { id = id};
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceService.GetByIdAsync(req);
        }
        [HttpPost("Add")]
        public async Task<DataResult<WorkspacesCreateResponseDTO>> Add([FromBody] WorkspaceCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceService.AddAsync(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<WorkspacesUpdateResponseDTO>> Update([FromBody] WorkspaceUpdateDTO req, [FromRoute] Guid id)
        {
            var reqId = new GetWorkspaceByIdRequest { id = id };
            if (reqId == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceService.Update(reqId,req);
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetWorkspaceByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceService.DeleteAsync(req);
        }

        [HttpGet("Archive/{id:guid}")]
        public async Task<DataResult<Guid>> Archive([FromRoute] Guid id)
        {
            var req = new GetWorkspaceByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceService.ArchiveAsync(req);
        }

        [HttpGet("GetCurrentUserWorkspaces")]
        public async Task<IActionResult> GetUserWorkspaces()
        {
            var result = await workspaceService.GetMyWorkspaces();
            return Ok(result);
        }

        [HttpGet("GetSharedWorkspaces")]
        public async Task<IActionResult> GetSharedWorkspaces()
        {
            var result = await workspaceService.GetSharedWorkspaces();
            return Ok(result);
        }
    }
}
