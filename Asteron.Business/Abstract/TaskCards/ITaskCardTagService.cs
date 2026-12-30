using Asteron.Shared.DTOs.TaskCardTags;
using Asteron.Shared.Models.TaskCardTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.TaskCards
{
    public interface ITaskCardTagService
    {
        Task<DataResult<List<TaskCardTagsListDTO>>> GetList();

        Task<DataResult<GetTaskCardTagsByIdResponse>> GetById(GetTaskCardTagsByIdRequest req);

        Task<DataResult<TaskCardTagsCreateResponseDTO>> Add(TaskCardTagsCreateDTO req);

        Task<DataResult<TaskCardTagsUpdateResponseDTO>> Update(TaskCardTagsUpdateDTO req, GetTaskCardTagsByIdRequest reqId);

        Task<DataResult<Guid>> Delete(GetTaskCardTagsByIdRequest req);

        Task<DataResult<List<GetTaskCardTagsByNameResponse>>> GetListByName(GetTaskCardTagsByNameRequest req);
    }
}
