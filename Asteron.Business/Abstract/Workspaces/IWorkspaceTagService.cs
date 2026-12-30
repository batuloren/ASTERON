using Asteron.Shared.DTOs.WorkspaceTags;
using Asteron.Shared.Models.WorkspaceTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.Workspaces
{
    public interface IWorkspaceTagService
    {
        Task<DataResult<List<WorkspaceTagsListDTO>>> GetList();

        Task<DataResult<GetWorkspaceTagsByIdResponse>> GetById(GetWorkspaceTagsByIdRequest req);

        Task<DataResult<WorkspaceTagsCreateResponseDTO>> Add(WorkspaceTagsCreateDTO req);

        Task<DataResult<WorkspaceTagsUpdateResponseDTO>> Update(WorkspaceTagsUpdateDTO req, GetWorkspaceTagsByIdRequest id);

        Task<DataResult<Guid>> Delete(GetWorkspaceTagsByIdRequest req);

        Task<DataResult<List<GetWorkspaceTagsByNameResponse>>> GetListByName(GetWorkspaceTagsByNameRequest req);
    }
}
