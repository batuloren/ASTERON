using Asteron.Business.Abstract.Lists;
using Asteron.Business.Concrete.Boards;
using Asteron.Shared.DTOs.Lists;
using Asteron.Shared.Models.Boards;
using Asteron.Shared.Models.Lists;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Mvc;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListController(IListService listService) : ControllerBase
    {

        [HttpGet("GetAll")]
        public async Task<DataResult<List<ListDetailDTO>>> GetAll()
        {
            return await listService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetListByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetListByIdRequest { Id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await listService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<ListCreateResponseDTO>> Add([FromBody] ListCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await listService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<ListUpdateResponseDTO>> Update([FromBody] ListUpdateDTO listUpdateDTO, [FromRoute] Guid id)
        {
            var req = new GetListByIdRequest { Id= id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await listService.Update(listUpdateDTO, req);
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetListByIdRequest { Id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await listService.Delete(req);
        }

        [HttpGet("Archive/{id:guid}")]
        public async Task<DataResult<Guid>> Archive([FromRoute] Guid id)
        {
            var req = new GetListByIdRequest { Id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await listService.ArchiveAsync(req);
        }

        //YARDIMCI METHODLAR

        [HttpGet("AllByBoardId/{id:guid}")]
        public async Task<DataResult<List<GetListsByBoardIdResponse>>> GetAllByBoardId([FromRoute] Guid id)
        {
            var req = new GetListsByBoardIdRequest { boardId = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await listService.GetListByBoardId(req);
        }
    }
}
