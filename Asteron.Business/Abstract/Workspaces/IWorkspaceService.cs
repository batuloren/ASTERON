using Asteron.Shared.DTOs.Workspaces;
using Asteron.Shared.Models.Workspaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.Workspaces
{
    public interface IWorkspaceService 
    {

        Task<DataResult<List<WorkspaceListDTO>>> GetList();

        Task<DataResult<GetWorkspaceByIdResponse>> GetByIdAsync(GetWorkspaceByIdRequest req);

        Task<DataResult<WorkspacesCreateResponseDTO>> AddAsync(WorkspaceCreateDTO req);

        Task<DataResult<WorkspacesUpdateResponseDTO>> Update(GetWorkspaceByIdRequest idReq, WorkspaceUpdateDTO req);

        Task<DataResult<Guid>> DeleteAsync(GetWorkspaceByIdRequest req);

        Task<DataResult<List<GetWorkspacesByUserIdResponse>>> GetByUserIdAsync(GetWorkspacesByUserIdRequest req);

        Task<DataResult<Guid>> ArchiveAsync(GetWorkspaceByIdRequest req);

        Task<DataResult<List<WorkspaceListDTO>>> GetMyWorkspaces();

        Task<DataResult<List<WorkspaceListDTO>>> GetSharedWorkspaces();
    }
}
