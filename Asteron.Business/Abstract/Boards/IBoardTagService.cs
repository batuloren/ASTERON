using Asteron.Shared.DTOs.BoardTags;
using Asteron.Shared.Models.BoardTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;


namespace Asteron.Business.Abstract.Boards
{
    public interface IBoardTagService
    {
        Task<DataResult<List<BoardTagsListDTO>>> GetList();

        Task<DataResult<GetBoardTagsByIdResponse>> GetById(GetBoardTagsByIdRequest req);

        Task<DataResult<BoardTagsCreateResponseDTO>> Add(BoardTagsCreateDTO req);

        Task<DataResult<BoardTagsUpdateResponseDTO>> Update(BoardTagsUpdateDTO req, GetBoardTagsByIdRequest reqId);

        Task<DataResult<Guid>> Delete(GetBoardTagsByIdRequest req);

        Task<DataResult<List<GetBoardTagsByNameResponse>>> GetListByName(GetBoardTagsByNameRequest req);
    }
}
