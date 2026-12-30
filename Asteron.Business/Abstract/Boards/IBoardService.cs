using Asteron.Shared.DTOs.Boards;
using Asteron.Shared.Models.Boards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.Boards
{
    public interface IBoardService
    {
        Task<DataResult<List<GetBoardsByWorkspaceIdResponse>>> GetListByWorkspace(GetBoardsByWorkspaceIdRequest req);

        Task<DataResult<List<BoardListDTO>>> GetAllList();

        Task<DataResult<GetBoardByIdResponse>> GetByIdAsync(GetBoardByIdRequest req);

        Task<DataResult<BoardCreateResponseDTO>> AddAsync(BoardCreateDTO req);

        Task<DataResult<BoardUpdateResponseDTO>> Update(BoardUpdateDTO req, GetBoardByIdRequest id);

        Task<DataResult<Guid>> Delete(GetBoardByIdRequest id);

        Task<DataResult<Guid>> ArchiveAsync(GetBoardByIdRequest req);
    }
}
