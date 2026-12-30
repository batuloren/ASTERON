using Asteron.Business.Abstract.Boards;
using Asteron.Shared.DTOs.BoardTags;
using Asteron.Shared.Models.BoardTags;
using Microsoft.AspNetCore.Mvc;
using Asteron.Shared.Results;


namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoardTagController(IBoardTagService BoardTagService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<BoardTagsListDTO>>> GetAll()
        {
            return await BoardTagService.GetList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetBoardTagsByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetBoardTagsByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz ID formatı!");
            return await BoardTagService.GetById(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<BoardTagsCreateResponseDTO>> Add([FromBody] BoardTagsCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await BoardTagService.Add(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<BoardTagsUpdateResponseDTO>> Update([FromBody] BoardTagsUpdateDTO req, [FromRoute] Guid id)
        {
            var reqId = new GetBoardTagsByIdRequest { id= id };
            if (reqId == null || req == null) throw new ArgumentNullException("Geçersiz format! ID belirtiniz! Eğer belirttiyseniz güncelleme alanını kontrol ediniz!");
            return await BoardTagService.Update(req, reqId);

        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetBoardTagsByIdRequest { id = id};
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await BoardTagService.Delete(req);
        }

        //YARDIMCI METHODLAR GETBYNAME

        [HttpPost("GetByName")]
        public async Task<DataResult<List<GetBoardTagsByNameResponse>>> GetByName([FromBody] GetBoardTagsByNameRequest req)
        {
            if (req == null) throw new ArgumentNullException("Lütfen etiket adı belirtiniz!");
            return await BoardTagService.GetListByName(req);
        }
    }
}
