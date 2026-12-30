using Asteron.Business.Abstract.Workspaces;
using Asteron.Shared.DTOs.WorkspaceTags;
using Asteron.Shared.Models.WorkspaceTags;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Identity.Client;
using Asteron.Shared.Results;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkspaceTagController(IWorkspaceTagService workspaceTagService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<WorkspaceTagsListDTO>>> GetAll()
        {
            return await workspaceTagService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetWorkspaceTagsByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetWorkspaceTagsByIdRequest { id = id};
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceTagService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<WorkspaceTagsCreateResponseDTO>> Add([FromBody] WorkspaceTagsCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceTagService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<WorkspaceTagsUpdateResponseDTO>> Update([FromBody] WorkspaceTagsUpdateDTO req , [FromRoute] Guid id)
        {
            var reqId = new GetWorkspaceTagsByIdRequest { id = id };
            if (reqId == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceTagService.Update(req, reqId);

        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetWorkspaceTagsByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await workspaceTagService.Delete(req);
        }

        //YARDIMCI METHODLAR GETBYNAME

        [HttpPost("GetByName")]
        public async Task<DataResult<List<GetWorkspaceTagsByNameResponse>>> GetByName([FromBody] GetWorkspaceTagsByNameRequest req)
        {
            if (req == null) throw new ArgumentNullException("Lütfen etiket adı belirtiniz!");
            return await workspaceTagService.GetListByName(req);
        }
    }
}
