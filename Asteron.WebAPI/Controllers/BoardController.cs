using Asteron.Business.Abstract.Boards;
using Asteron.Shared.DTOs.Boards;
using Asteron.Shared.Models.BoardMembers;
using Asteron.Shared.Models.Boards;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Asteron.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BoardController(IBoardService boardService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<DataResult<List<BoardListDTO>>> GetAll()
        {
            return await boardService.GetAllList();
        }

        [HttpGet("GetById/{id:guid}")]
        public async Task<DataResult<GetBoardByIdResponse>> GetById([FromRoute] Guid id)
        {
            var req = new GetBoardByIdRequest { id  = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardService.GetByIdAsync(req);
        }

        [HttpPost("Add")]
        public async Task<DataResult<BoardCreateResponseDTO>> Add([FromBody] BoardCreateDTO req)
        {
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardService.AddAsync(req);
        }

        [HttpPost("Update/{id:guid}")]
        public async Task<DataResult<BoardUpdateResponseDTO>> Update([FromBody] BoardUpdateDTO boardUpdateDTO, [FromRoute] Guid id)
        {
            var req = new GetBoardByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardService.Update(boardUpdateDTO, req);
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<DataResult<Guid>> Delete([FromRoute] Guid id)
        {
            var req = new GetBoardByIdRequest { id = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardService.Delete(req);
        }

        [HttpGet("Archive/{id:guid}")]
        public async Task<DataResult<Guid>> Archive([FromRoute] Guid id)
        {
            var req = new GetBoardByIdRequest { id = id};
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardService.ArchiveAsync(req);
        }

        //YARDIMCI METHODLAR GETBYWORKSPACEID

        [HttpGet("AllByWSID/{id:guid}")]
        public async Task<DataResult<List<GetBoardsByWorkspaceIdResponse>>> GetAllByWSID([FromRoute] Guid id)
        {
            var req = new GetBoardsByWorkspaceIdRequest { workspaceId = id };
            if (req == null) throw new ArgumentNullException("Geçersiz format!");
            return await boardService.GetListByWorkspace(req);

        }
    }
}
