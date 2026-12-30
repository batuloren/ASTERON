using Asteron.Business.Abstract.TaskCards;
using Asteron.Shared.DTOs.TaskCardTags;
using Asteron.Shared.Models.TaskCardTags;
using Microsoft.AspNetCore.Mvc;
using Asteron.Shared.Results;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskCardTagController(ITaskCardTagService TaskCardTagService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<TaskCardTagsListDTO>>> GetAll()
        {
            return await TaskCardTagService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetTaskCardTagsByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetTaskCardTagsByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await TaskCardTagService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<TaskCardTagsCreateResponseDTO>> Add([FromBody] TaskCardTagsCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await TaskCardTagService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<TaskCardTagsUpdateResponseDTO>> Update([FromBody] TaskCardTagsUpdateDTO req, [FromRoute] Guid id)
        {
            var reqId = new GetTaskCardTagsByIdRequest { id = id };
            if (reqId == null || req == null) throw new ArgumentNullException("Geçersiz format! ID belirtiniz! Eğer belirttiyseniz güncelleme alanını kontrol ediniz!");
            return await TaskCardTagService.Update(req, reqId);

        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetTaskCardTagsByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await TaskCardTagService.Delete(req);
        }

        //YARDIMCI METHODLAR GETBYNAME

        [HttpPost("GetByName")]
        public async Task<DataResult<List<GetTaskCardTagsByNameResponse>>> GetByName([FromBody] GetTaskCardTagsByNameRequest req)
        {
            if (req == null) throw new ArgumentNullException("Lütfen etiket adı belirtiniz!");
            return await TaskCardTagService.GetListByName(req);
        }
    }

}
