using Asteron.Shared.DTOs.TaskCardAttachments;
using Asteron.Shared.Models.TaskCardAttachments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;


namespace Asteron.Business.Abstract.TaskCards
{
    public interface ITaskCardAttachmentService
    {
        Task<DataResult<List<TaskCardAttachmentsListDTO>>> GetList();

        Task<DataResult<GetTaskCardAttachmentsByIdResponse>> GetById(GetTaskCardAttachmentsByIdRequest req);

        Task<DataResult<TaskCardAttachmentsCreateResponseDTO>> Add(TaskCardAttachmentsCreateDTO req);

        Task<DataResult<TaskCardAttachmentsUpdateResponseDTO>> Update(TaskCardAttachmentsUpdateDTO req, GetTaskCardAttachmentsByIdRequest reqId);

        Task<DataResult<Guid>> Delete(GetTaskCardAttachmentsByIdRequest req);

        Task<DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>> GetListByTaskCardId(GetTaskCardAttachmentsByTaskCardIdRequest req);
    }
}
