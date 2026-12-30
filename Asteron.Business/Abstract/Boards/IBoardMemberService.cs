using Asteron.Shared.DTOs.BoardMembers;
using Asteron.Shared.Models.BoardMembers;
using Asteron.Shared.Models.Boards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;
namespace Asteron.Business.Abstract.Boards
{
    public interface IBoardMemberService
    {
        Task<DataResult<List<BoardMembersListDTO>>> GetList();

        Task<DataResult<GetBoardMembersByIdResponse>> GetById(GetBoardMembersByIdRequest req);

        Task<DataResult<BoardMembersCreateResponseDTO>> Add(BoardMembersCreateDTO req);

        Task<DataResult<BoardMembersUpdateResponseDTO>> Update(BoardMembersUpdateDTO req, GetBoardMembersByIdRequest id);

        Task<DataResult<Guid>> Delete(GetBoardMembersByIdRequest req);

        Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetListByBoardId(GetBoardMembersByBoardIdRequest req);

        Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetMyMembershipsAsync();
    }
}
