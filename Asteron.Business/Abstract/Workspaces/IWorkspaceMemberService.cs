using Asteron.Shared.DTOs.WorkspaceMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Models.Workspaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.Workspaces
{
    public interface IWorkspaceMemberService
    {
        Task<DataResult<List<WorkspaceMembersListDTO>>> GetList();

        Task<DataResult<GetWorkspaceMembersByIdResponse>> GetById(GetWorkspaceMembersByIdRequest req);

        Task<DataResult<WorkspaceMembersCreateResponseDTO>> Add(WorkspaceMembersCreateDTO req);

        Task<DataResult<WorkspaceMembersUpdateResponseDTO>> Update(WorkspaceMembersUpdateDTO req, GetWorkspaceMembersByIdRequest id);

        Task<DataResult<Guid>> Delete(GetWorkspaceMembersByIdRequest req);

        Task<DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>> GetListByWorkspaceId(GetWorkspaceMembersByWorkspaceIdRequest req);

        Task<DataResult<List<WorkspaceMembersListDTO>>> GetMyMembershipsAsync();
    }
}
