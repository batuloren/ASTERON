using Asteron.Business.Abstract.TaskCards;
using Asteron.Shared.DTOs.TaskCardAttachments;
using Asteron.Shared.Models.TaskCardAttachments;
using Microsoft.AspNetCore.Mvc;
using Asteron.Shared.Results;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskCardAttachmentController(ITaskCardAttachmentService taskCardAttachmentService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<TaskCardAttachmentsListDTO>>> GetList()
        {
            return await taskCardAttachmentService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetTaskCardAttachmentsByIdResponse>> GetById([FromRoute]Guid id)
        {
            var req = new GetTaskCardAttachmentsByIdRequest { id  = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardAttachmentService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<TaskCardAttachmentsCreateResponseDTO>> Add([FromBody] TaskCardAttachmentsCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardAttachmentService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<TaskCardAttachmentsUpdateResponseDTO>> Update([FromBody] TaskCardAttachmentsUpdateDTO req , [FromRoute]Guid id)
        {
            var reqId = new GetTaskCardAttachmentsByIdRequest { id = id };
            if (reqId == null ||req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardAttachmentService.Update(req, reqId);
        }
        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute]Guid id)
        {
            var req = new GetTaskCardAttachmentsByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardAttachmentService.Delete(req);
        }

        //YARDIMCI METHODLAR

        [HttpGet("GetByTaskCardId/{id:guid}")]
        public async Task<DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>> GetByTaskCardId([FromRoute] Guid id)
        {
            var req = new GetTaskCardAttachmentsByTaskCardIdRequest { taskCardId  = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await taskCardAttachmentService.GetListByTaskCardId(req);
        }

    }
}
