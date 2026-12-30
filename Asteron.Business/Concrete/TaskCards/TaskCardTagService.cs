using Asteron.Business.Abstract.TaskCards;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.TaskCards;
using Asteron.Shared.DTOs.TaskCardTags;
using Asteron.Shared.Models.TaskCards;
using Asteron.Shared.Models.TaskCardTags;
using Asteron.Shared.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.TaskCards
{
    public class TaskCardTagService(IGenericRepository<TaskCardTag> taskCardTagRepository) : ITaskCardTagService
    {
        public async Task<DataResult<List<TaskCardTagsListDTO>>> GetList()
        {
            var taskCardTags = await taskCardTagRepository.GetAllAsync();

            if (taskCardTags.Count == 0)
            {
                return DataResult<List<TaskCardTagsListDTO>>.Success(new List<TaskCardTagsListDTO>(), "Henüz etiket oluşturulmamış.");
            };

            var data = taskCardTags.Select(x => new TaskCardTagsListDTO
            {
                Id = x.Id,
                Name = x.Name,
                taskCardId = x.taskCardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt

            }).ToList();

            return DataResult<List<TaskCardTagsListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetTaskCardTagsByIdResponse>> GetById(GetTaskCardTagsByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<GetTaskCardTagsByIdResponse>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            var taskCardTag = await taskCardTagRepository.GetByIdAsync(req.id);

            if(taskCardTag == null)
            {
                return DataResult<GetTaskCardTagsByIdResponse>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!");
            };

            var data = new GetTaskCardTagsByIdResponse
            {

                Name = taskCardTag.Name,
                taskCardId = taskCardTag.taskCardId,
                CreatedBy = taskCardTag.CreatedBy,
                CreatedAt = taskCardTag.CreatedAt
            };

            return DataResult<GetTaskCardTagsByIdResponse>.Success(data, "İlgili kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<TaskCardTagsCreateResponseDTO>> Add(TaskCardTagsCreateDTO req)
        {
            if (req == null)
            {
                return DataResult<TaskCardTagsCreateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };

            var newTaskCardTag = new TaskCardTag
            {
                Id = Guid.NewGuid(),
                Name = req.Name,
                taskCardId = req.taskCardId,
                CreatedBy = req.CreatedBy,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            await taskCardTagRepository.AddAsync(newTaskCardTag);
            await taskCardTagRepository.SaveAsync();

            var data = new TaskCardTagsCreateResponseDTO
            {
                Id = newTaskCardTag.Id,
                Name = newTaskCardTag.Name,
                taskCardId = newTaskCardTag.taskCardId,
                CreatedBy = newTaskCardTag.CreatedBy,  //ORIGINALLY OWNER DETERMINAION
                CreatedAt = newTaskCardTag.CreatedAt //DATETIME.UTCNOW
            };

            return DataResult<TaskCardTagsCreateResponseDTO>.Success(data, "Kayıt başarıyla oluşturuldu!");

        }
        public async Task<DataResult<TaskCardTagsUpdateResponseDTO>> Update(TaskCardTagsUpdateDTO req, GetTaskCardTagsByIdRequest reqId)
        {
            if (reqId == null)
            {
                return DataResult<TaskCardTagsUpdateResponseDTO>.Failure($"Belirtilen ID = {reqId.id} ile eşleşen kayıt bulunamadı!");
            };

            if (req == null)
            {
                return DataResult<TaskCardTagsUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };

            var existingTaskCardTag = await taskCardTagRepository.GetByIdAsync(reqId.id);
            if (existingTaskCardTag == null)
            {
                return DataResult<TaskCardTagsUpdateResponseDTO>.Failure("Belirtilen ID ile eşleşen görev kartı etiketi bulunamadı!");
            };

            existingTaskCardTag.Name = req.Name;
            existingTaskCardTag.taskCardId = req.taskCardId;

            await taskCardTagRepository.Update(existingTaskCardTag);
            await taskCardTagRepository.SaveAsync();

            var data = new TaskCardTagsUpdateResponseDTO //ROTATION* CHECK-BACK???
            {
                Id = existingTaskCardTag.Id,
                Name = existingTaskCardTag.Name,
                taskCardId = existingTaskCardTag.taskCardId,
                CreatedBy = existingTaskCardTag.CreatedBy, //NON-CHANGABLE
                CreatedAt = existingTaskCardTag.CreatedAt //NON-CHANGABLE
            };

            return DataResult<TaskCardTagsUpdateResponseDTO>.Success(data, "İlgili kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetTaskCardTagsByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<Guid>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            await taskCardTagRepository.DeleteAsync(req.id);
            await taskCardTagRepository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        //YARDIMCI METODLAR

        public async Task<DataResult<List<GetTaskCardTagsByNameResponse>>> GetListByName(GetTaskCardTagsByNameRequest req)
        {
            if (req == null)
            {
                return DataResult<List<GetTaskCardTagsByNameResponse>>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            var taskCardTags = await taskCardTagRepository.GetWhereAsync(x => x.Name == req.Name);
            if (taskCardTags == null)
            {
                return DataResult<List<GetTaskCardTagsByNameResponse>>.Success(new List<GetTaskCardTagsByNameResponse>(), "Belirtilen isim için etiket kaydı bulunamadı!");
            }

            var data = taskCardTags.Select(x => new GetTaskCardTagsByNameResponse
            {
                Id = x.Id,
                taskCardId = x.taskCardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

            }).ToList();

            return DataResult<List<GetTaskCardTagsByNameResponse>>.Success(data, "İlgili isimle eşleşen etiketler başarıyla getirildi!");
        }
    }
}

