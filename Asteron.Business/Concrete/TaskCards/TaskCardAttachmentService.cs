using Asteron.Business.Abstract.TaskCards;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.TaskCardAttachments;
using Asteron.Shared.DTOs.TaskCardMembers;
using Asteron.Shared.DTOs.TaskCardTags;
using Asteron.Shared.Models.TaskCardAttachments;
using Asteron.Shared.Models.TaskCardTags;
using Asteron.Shared.Results;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.TaskCards
{
    public class TaskCardAttachmentService(IGenericRepository<TaskCardAttachment> taskCardAttachmentRepository) : ITaskCardAttachmentService
    {
        public async Task<DataResult<List<TaskCardAttachmentsListDTO>>> GetList()
        {
            var taskCardAttachments = await taskCardAttachmentRepository.GetAllAsync();

            if (taskCardAttachments.Count == 0)
            {
                return DataResult<List<TaskCardAttachmentsListDTO>>.Success(new List<TaskCardAttachmentsListDTO>(), "Henüz dosya eklenmemiş.");
            };
     
            var data = taskCardAttachments.Select(x => new TaskCardAttachmentsListDTO
            {
                Id = x.Id,
                taskCardId = x.taskCardId,
                fileName = x.FileName,
                fullPath = x.FullPath,

            }).ToList();

            return DataResult<List<TaskCardAttachmentsListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetTaskCardAttachmentsByIdResponse>> GetById(GetTaskCardAttachmentsByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<GetTaskCardAttachmentsByIdResponse>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };
           
            var taskCardAttachment = await taskCardAttachmentRepository.GetByIdAsync(req.id);

            if(taskCardAttachment == null)
            {
                return DataResult<GetTaskCardAttachmentsByIdResponse>.Failure("İlgili ID ile eşleşen kayıt bulunamadı!");
            };

            var data = new GetTaskCardAttachmentsByIdResponse
            {

                Id = taskCardAttachment.Id,
                taskCardId = taskCardAttachment.taskCardId,
                fileName = taskCardAttachment.FileName,
                fullPath = taskCardAttachment.FullPath,

            };

            return DataResult<GetTaskCardAttachmentsByIdResponse>.Success(data, "İlgili kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<TaskCardAttachmentsCreateResponseDTO>> Add(TaskCardAttachmentsCreateDTO req)
        {
            if (req == null)
            {
                return DataResult<TaskCardAttachmentsCreateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };

            var newtaskCardAttachment = new TaskCardAttachment
            {
                Id = Guid.NewGuid(),
                taskCardId = req.taskCardId,
                FileName = req.fileName,
                FullPath = req.fullPath,
            };

            await taskCardAttachmentRepository.AddAsync(newtaskCardAttachment);
            await taskCardAttachmentRepository.SaveAsync();

            var data = new TaskCardAttachmentsCreateResponseDTO
            {
                Id = newtaskCardAttachment.Id,
                taskCardId = newtaskCardAttachment.taskCardId,
                fileName = newtaskCardAttachment.FileName,
                fullPath = newtaskCardAttachment.FullPath,
            };

            return DataResult<TaskCardAttachmentsCreateResponseDTO>.Success(data, "Kayıt başarıyla oluşturuldu!");

        }
        public async Task<DataResult<TaskCardAttachmentsUpdateResponseDTO>> Update(TaskCardAttachmentsUpdateDTO req, GetTaskCardAttachmentsByIdRequest reqId)
        {

            if (reqId == null)
            {
                return DataResult<TaskCardAttachmentsUpdateResponseDTO>.Failure($"Belirtilen ID = {reqId.id} ile eşleşen kayıt bulunamadı!");
            };
            
            if (req == null)
            {
                return DataResult<TaskCardAttachmentsUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };
            
            var existingtaskCardAttachment = await taskCardAttachmentRepository.GetByIdAsync(reqId.id);

            if (existingtaskCardAttachment == null)
            {
                return DataResult<TaskCardAttachmentsUpdateResponseDTO>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!");
            }

            existingtaskCardAttachment.FileName = req.fileName;
            existingtaskCardAttachment.FullPath = req.fullPath;

            await taskCardAttachmentRepository.Update(existingtaskCardAttachment);
            await taskCardAttachmentRepository.SaveAsync();

            var data = new TaskCardAttachmentsUpdateResponseDTO //ROTATION* CHECK-BACK???
            {
                Id = existingtaskCardAttachment.Id,
                fileName = existingtaskCardAttachment.FileName,
                fullPath = existingtaskCardAttachment.FullPath,
            };

            return DataResult<TaskCardAttachmentsUpdateResponseDTO>.Success(data,"Kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetTaskCardAttachmentsByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<Guid>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            await taskCardAttachmentRepository.DeleteAsync(req.id);
            await taskCardAttachmentRepository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        //YARDIMCI METHODLAR

        public async Task<DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>> GetListByTaskCardId(GetTaskCardAttachmentsByTaskCardIdRequest req)
        {
            if (req == null)
            {
                return DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            var taskCardAttachments = await taskCardAttachmentRepository.GetWhereAsync(x => x.taskCardId == req.taskCardId);
            if (taskCardAttachments == null)
            {
                return DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>.
                    Success(new List<GetTaskCardAttachmentsByTaskCardIdResponse>(), "Belirtilen görev kartı içerisinde henüz eklenmiş dosya yok.");
            };

            var data = taskCardAttachments.Select(x => new GetTaskCardAttachmentsByTaskCardIdResponse
            {
                Id = x.Id,
                fileName = x.FileName,
                fullPath = x.FullPath,

            }).ToList();

            return DataResult<List<GetTaskCardAttachmentsByTaskCardIdResponse>>.Success(data, "İlgili görev kartı ile eşleşen dosya ekleri başarıyla getirildi!");
        }
    }
}

