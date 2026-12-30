using Asteron.Shared.DTOs.TaskCardMembers;
using Asteron.Shared.DTOs.WorkspaceMembers;
using Asteron.Shared.Models.TaskCardMembers;
using Asteron.Shared.Models.TaskCards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.TaskCards
{
    public interface ITaskCardMemberService
    {
        Task<DataResult<List<TaskCardMembersListDTO>>> GetList();

        Task<DataResult<GetTaskCardMembersByIdResponse>> GetById(GetTaskCardMembersByIdRequest reqId);

        Task<DataResult<TaskCardMembersCreateResponseDTO>> Add(TaskCardMembersCreateDTO req);

        Task<DataResult<TaskCardMembersUpdateResponseDTO>> Update(TaskCardMembersUpdateDTO req, GetTaskCardMembersByIdRequest reqId);

        Task<DataResult<Guid>> Delete(GetTaskCardMembersByIdRequest req);

        Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetListByTaskCardId(GetTaskCardMembersByTaskCardIdRequest req);

        Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetMyMembershipsAsync();
    }
}
