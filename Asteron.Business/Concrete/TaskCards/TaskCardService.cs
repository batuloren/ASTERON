using Asteron.Business.Abstract.Auth;
using Asteron.Business.Abstract.TaskCards;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.Lists;
using Asteron.Shared.DTOs.TaskCards;
using Asteron.Shared.Models.Lists;
using Asteron.Shared.Models.TaskCards;
using Asteron.Shared.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.TaskCards
{
    public class TaskCardService(IGenericRepository<TaskCard> taskCardRepository, ICurrentUserService currentUser) : ITaskCardService
    {
        public async Task<DataResult<List<TaskCardListDTO>>> GetList()
        {
            var allList = await taskCardRepository.GetAllAsync();

            if (allList == null)
            {
                return DataResult<List<TaskCardListDTO>>.Success(new List<TaskCardListDTO>(), "Henüz bir görev kartı bulunmuyor!");
            };

            var data = allList.Select(x => new TaskCardListDTO
            {
                Id = x.Id,
                listId = x.listId,

                Name = x.Name,
                Description = x.Description,

                Priority = x.Priority,

                DueDate = x.DueDate,

                Position = x.Position,

                CreatedAt = x.CreatedAt,
                CreatedBy = x.CreatedBy,

                DoneAt = x.DoneAt,

                DeletedAt = x.DeletedAt,
                DeletedBy = x.DeletedBy,

                ArchivedAt = x.ArchivedAt,
                ArchivedBy = x.ArchivedBy,

            }).ToList();

            return DataResult<List<TaskCardListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetTaskCardByIdResponse>> GetById(GetTaskCardByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<GetTaskCardByIdResponse>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };
            
            var taskCard = await taskCardRepository.GetByIdAsync(req.id);

            if (taskCard == null)
            {
                return DataResult<GetTaskCardByIdResponse>.Failure("Belirtilen ID numarasına sahip liste bulunamadı!");
            };

            var data = new GetTaskCardByIdResponse
            {
                Id = taskCard.Id,
                listId = taskCard.listId,

                Name = taskCard.Name,
                Description = taskCard.Description,

                Priority = taskCard.Priority,

                DueDate = taskCard.DueDate,

                Position = taskCard.Position,

                CreatedAt = taskCard.CreatedAt,
                CreatedBy = taskCard.CreatedBy,

                DoneAt = taskCard.DoneAt,

                DeletedAt = taskCard.DeletedAt,
                DeletedBy = taskCard.DeletedBy,

                ArchivedAt = taskCard.ArchivedAt,
                ArchivedBy = taskCard.ArchivedBy,
            };

            return DataResult<GetTaskCardByIdResponse>.Success(data, "İlgili kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<TaskCardCreateResponseDTO>> Add(TaskCardCreateDTO req)
        {
            if (req == null)
            {
                return DataResult<TaskCardCreateResponseDTO>.Failure("Geçersiz format. Eksik veya yanlış alanları kontrol edin!");
            }
            ;

            var newTaskCard = new TaskCard
            {
                Id = Guid.NewGuid(),
                listId = req.listId,

                Name = req.Name,
                Description = req.Description,
                Priority = req.Priority,

                DueDate = req.DueDate,
                
                Position = req.Position,

                CreatedBy = currentUser.UserId,
                CreatedAt = DateTimeOffset.UtcNow,

                DoneAt = null,

            };
            await taskCardRepository.AddAsync(newTaskCard);
            await taskCardRepository.SaveAsync();

            var data = new TaskCardCreateResponseDTO
            {
                Id = newTaskCard.Id,
                listId = newTaskCard.listId,

                Name = newTaskCard.Name,
                Description = newTaskCard.Description,
                Priority = newTaskCard.Priority,

                DueDate = newTaskCard.DueDate,

                Position = newTaskCard.Position,

                CreatedBy = newTaskCard.CreatedBy,
                CreatedAt = newTaskCard.CreatedAt,

                DoneAt = newTaskCard.DoneAt,

            };

            return DataResult<TaskCardCreateResponseDTO>.Success(data, "Kayıt başarıyla oluşturuldu!");

        }

        public async Task<DataResult<TaskCardUpdateResponseDTO>> Update(TaskCardUpdateDTO req, GetTaskCardByIdRequest idReq)
        {
            if (idReq == null)
            {
                return DataResult<TaskCardUpdateResponseDTO>.Failure($"Belirtilen ID = {idReq.id} ile eşleşen kayıt bulunamadı!");
            };

            if (req == null) 
            {
                return DataResult<TaskCardUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };
          
            var existingTaskCard= await taskCardRepository.GetByIdAsync(idReq.id);

            if (existingTaskCard == null) 
            {
                return DataResult<TaskCardUpdateResponseDTO>.Failure("Belirtilen ID ile eşleşen görev kartı bulunamadı!");
            };

            existingTaskCard.listId = req.listId;

            existingTaskCard.Name = req.Name;
            existingTaskCard.Description = req.Description;

            existingTaskCard.Priority = req.Priority;

            existingTaskCard.DueDate = req.DueDate;

            existingTaskCard.Position = req.Position;

            existingTaskCard.DoneAt = req.DoneAt;

            existingTaskCard.ArchivedBy = currentUser.UserId; 
            existingTaskCard.ArchivedAt = req.ArchivedAt;

            await taskCardRepository.Update(existingTaskCard);
            await taskCardRepository.SaveAsync();

            var data = new TaskCardUpdateResponseDTO
            {
                Id = existingTaskCard.Id,
                listId = existingTaskCard.listId,
                Name = existingTaskCard.Name,
                Description = existingTaskCard.Description,

                Priority = existingTaskCard.Priority,

                DueDate = existingTaskCard.DueDate,

                Position = existingTaskCard.Position,

                DoneAt = existingTaskCard.DoneAt,

                CreatedBy = existingTaskCard.CreatedBy,
                CreatedAt = existingTaskCard.CreatedAt,

                DeletedBy = existingTaskCard.DeletedBy,
                DeletedAt = existingTaskCard.DeletedAt,

                ArchivedAt = existingTaskCard.ArchivedAt,
                ArchivedBy = existingTaskCard.ArchivedBy,
            };

            return DataResult<TaskCardUpdateResponseDTO>.Success(data, "Kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetTaskCardByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<Guid>.Failure("Belirtilen ID ile eşleşen görev kartı bulunamadı!");
            };
           
            var existingList = taskCardRepository.GetByIdAsync(req.id);

            if (existingList == null)
            {
                return DataResult<Guid>.Failure("Belirtilen ID ile eşleşen görev kartı bulunamadı!");
            };

            await taskCardRepository.DeleteAsync(req.id);
            await taskCardRepository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        public async Task<DataResult<Guid>> ArchiveAsync(GetTaskCardByIdRequest req)
        {
            var existingTaskCard = await taskCardRepository.GetByIdAsync(req.id);
            if(existingTaskCard == null) { return DataResult<Guid>.Failure("Belirtilen ID değerine sahip görev kartı bulunamadı!"); }

            existingTaskCard.ArchivedAt = DateTimeOffset.UtcNow;

            await taskCardRepository.Update(existingTaskCard);
            await taskCardRepository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "Belirtlen ID değerine sahip görev kartı " + existingTaskCard.ArchivedAt + " tarihi itibariyle başarıyla arşivlenmiştir!");
        }

        //YARDIMCI METHODLAR
        public async Task<DataResult<List<GetTaskCardListByListIdResponse>>> GetListByListId(GetTaskCardListByListIdRequest req)
        {
            if (req == null)
            {
                return DataResult<List<GetTaskCardListByListIdResponse>>.Failure("Belirtilen ID ile eşleşen liste bulunamadı!");
            };

            var allTaskCards = await taskCardRepository.GetWhereAsync(x => x.listId == req.Id);

            if(allTaskCards == null)
            {
                return DataResult<List<GetTaskCardListByListIdResponse>>.Success(new List<GetTaskCardListByListIdResponse>(), "Henüz görev kartı eklenmemiş...");
            };

            var data = allTaskCards.Select(x => new GetTaskCardListByListIdResponse
            {
                Id = x.Id,
                listId = x.listId,

                Name = x.Name,
                Description = x.Description,

                Priority = x.Priority,

                DueDate = x.DueDate,

                Position = x.Position,

                CreatedAt = x.CreatedAt,
                CreatedBy = x.CreatedBy,

                DoneAt = x.DoneAt,

                DeletedAt = x.DeletedAt,
                DeletedBy = x.DeletedBy,

                ArchivedAt = x.ArchivedAt,
                ArchivedBy = x.ArchivedBy,

            }).ToList();

            return DataResult<List<GetTaskCardListByListIdResponse>>.Success(data, "İlgili listeye ait görev kartları başarıyla getirildi!");
        }

    }
}
