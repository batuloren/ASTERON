using Asteron.Business.Abstract.TaskCards;
using Asteron.Business.Concrete.Boards;
using Asteron.Business.Concrete.Workspaces;
using Asteron.DataAccess.Entities;
using Asteron.Shared.DTOs.TaskCards;
using Asteron.Shared.Models.Boards;
using Asteron.Shared.Models.TaskCards;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asteron.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TaskCardController(ITaskCardService taskCardService) : ControllerBase
    {

        [HttpGet("GetAll")]
        public async Task<DataResult<List<TaskCardListDTO>>> GetAll()
        {
           return await taskCardService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetTaskCardByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetTaskCardByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<TaskCardCreateResponseDTO>> Add([FromBody] TaskCardCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<TaskCardUpdateResponseDTO>> Update([FromBody] TaskCardUpdateDTO listUpdateDTO, [FromRoute] Guid id)
        {
            var req = new GetTaskCardByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardService.Update(listUpdateDTO, req);
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetTaskCardByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardService.Delete(req);
        }
        [HttpGet("Archive/{id:guid}")]
        public async Task<DataResult<Guid>> Archive([FromRoute] Guid id)
        {
            var req = new GetTaskCardByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardService.ArchiveAsync(req);
        }

        //YARDIMCI METHODLAR
        [HttpGet("AllByListId/{listId:guid}")]
        public async Task<DataResult<List<GetTaskCardListByListIdResponse>>> GetAllByListdId([FromRoute] Guid listId)
        {
            var req = new GetTaskCardListByListIdRequest { Id  = listId };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardService.GetListByListId(req);
        }
    }
}
