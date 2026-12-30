using Asteron.Shared.DTOs.TaskCards;
using Asteron.Shared.Models.TaskCards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Abstract.TaskCards
{
    public interface ITaskCardService
    {
        Task<DataResult<List<TaskCardListDTO>>> GetList();

        Task<DataResult<List<GetTaskCardListByListIdResponse>>> GetListByListId(GetTaskCardListByListIdRequest req);

        Task<DataResult<GetTaskCardByIdResponse>> GetById(GetTaskCardByIdRequest req);

        Task<DataResult<TaskCardCreateResponseDTO>> Add(TaskCardCreateDTO req);

        Task<DataResult<TaskCardUpdateResponseDTO>> Update(TaskCardUpdateDTO req, GetTaskCardByIdRequest id);

        Task<DataResult<Guid>> Delete(GetTaskCardByIdRequest id);

        Task<DataResult<Guid>> ArchiveAsync(GetTaskCardByIdRequest req);
    }
}
