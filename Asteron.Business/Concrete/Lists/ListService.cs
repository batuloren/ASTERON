using Asteron.Business.Abstract.Auth;
using Asteron.Business.Abstract.Lists;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.Boards;
using Asteron.Shared.DTOs.Lists;
using Asteron.Shared.Models.Lists;
using Asteron.Shared.Results;
using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Identity.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.Lists
{
    public class ListService (IGenericRepository<List> listRepository, 
                              IGenericRepository<TaskCard> taskCardRepository,
                              ICurrentUserService currentUser) : IListService
    {
        public async Task<DataResult<List<ListDetailDTO>>> GetList()
        {
            var allList = await listRepository.GetAllAsync();

            if (allList == null)
            {
                return DataResult<List<ListDetailDTO>>.Success(new List<ListDetailDTO>() ,"Listelere ait kayıt bulunamadı!");
            };

            var data = allList.Select(x => new ListDetailDTO
            {
                Id = x.Id,
                Name = x.Name,
                boardId = x.boardId,

                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

                DeletedBy = x.DeletedBy,
                DeletedAt = x.DeletedAt,

                ArchivedBy = x.ArchivedBy,
                ArchivedAt = x.ArchivedAt,

            }).ToList();

            return DataResult<List<ListDetailDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
            
        }

        public async Task<DataResult<GetListByIdResponse>> GetById(GetListByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<GetListByIdResponse>.Failure("Geçersiz veya yanlış ID!");
            };

            var list = await listRepository.GetByIdAsync(req.Id);

            if(list == null)
            {
                return DataResult<GetListByIdResponse>.Failure($"Belirtilen ID = {req.Id} ile eşleşen kayıt bulunamadı!");
            };

            var data = new GetListByIdResponse
            {
                Id = list.Id,
                Name = list.Name,
                boardId = list.boardId,

                CreatedBy = list.CreatedBy,
                CreatedAt = list.CreatedAt,

                DeletedBy = list.DeletedBy,
                DeletedAt = list.DeletedAt,

                ArchivedBy = list.ArchivedBy,
                ArchivedAt = list.ArchivedAt,
            };

            return DataResult<GetListByIdResponse>.Success(data, "Kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<ListCreateResponseDTO>> Add(ListCreateDTO req)
        {
            if(req == null)
            {
                return DataResult<ListCreateResponseDTO>.Failure("Geçersiz format. Lütfen tüm alanları doldurunuz!");
            };

            var existingLists = await listRepository.GetAllAsync();

            var nextPosition = existingLists
                              .Where(x => x.boardId == req.boardId && x.DeletedAt == null)
                              .Select(x => x.Position)
                              .DefaultIfEmpty(-1)
                              .Max() + 1;

            var newList = new List
            {
                Id = Guid.NewGuid(),
                Name = req.Name,
                boardId = req.boardId,

                Position = nextPosition,

                CreatedBy = currentUser.UserId,
                CreatedAt= DateTimeOffset.UtcNow,

            };
            await listRepository.AddAsync(newList);
            await listRepository.SaveAsync();

            var data = new ListCreateResponseDTO
            {
                Id = newList.Id,
                Name = newList.Name,
                boardId = newList.boardId,

                Position =  newList.Position,

                CreatedBy = newList.CreatedBy,
                CreatedAt = newList.CreatedAt,

                DeletedBy = newList.DeletedBy,
                DeletedAt = newList.DeletedAt,

                ArchivedBy = newList.ArchivedBy,
                ArchivedAt = newList.ArchivedAt,
            };

            return DataResult<ListCreateResponseDTO>.Success(data, "Kayıt başarıyla oluşturuldu!");
        }

        public async Task<DataResult<ListUpdateResponseDTO>> Update(ListUpdateDTO req , GetListByIdRequest idReq)
        {
            if (idReq == null)
            {
                return DataResult<ListUpdateResponseDTO>.Failure($"Belirtilen ID = {idReq.Id} ile eşleşen kayıt bulunamadı!");
            };

            if (req == null)
            {
                return DataResult<ListUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };
            
            var existingList = await listRepository.GetByIdAsync(idReq.Id);

            if (existingList == null)
            {
                return DataResult<ListUpdateResponseDTO>.Failure("Belirtilen ID ile eşleşen liste bulunamadı!");
            }
            ;

            existingList.boardId = req.boardId;
            existingList.Name = req.Name;

            existingList.Position = req.Position;

            existingList.ArchivedBy = req.ArchivedBy;
            existingList.ArchivedAt = req.ArchivedAt;

            existingList.DeletedBy = req.DeletedBy;
            existingList.DeletedAt = req.DeletedAt;

            await listRepository.Update(existingList);
            await listRepository.SaveAsync();

            var data = new ListUpdateResponseDTO
            {
                Id = existingList.Id,
                boardId = existingList.boardId,
                Name = existingList.Name,
                
                Position = existingList.Position,

                CreatedBy = existingList.CreatedBy,
                CreatedAt = existingList.CreatedAt,

                DeletedBy = existingList.DeletedBy,
                DeletedAt = existingList.DeletedAt,

                ArchivedAt = existingList.ArchivedAt,
                ArchivedBy = existingList.ArchivedBy,
            };

            return DataResult<ListUpdateResponseDTO>.Success(data, "Kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetListByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<Guid>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };
            

            var existingList = listRepository.GetByIdAsync(req.Id);


            if (existingList == null)
            {
                return DataResult<Guid>.Failure($"Belirtilen ID = {req.Id} ile eşleşen kayıt bulunamadı!");
            }

            await listRepository.DeleteAsync(req.Id);
            await listRepository.SaveAsync();

            var data = req.Id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        public async Task<DataResult<Guid>> ArchiveAsync(GetListByIdRequest req)
        {
            var existingList = await listRepository.GetByIdAsync(req.Id);
            if (existingList == null) { return DataResult<Guid>.Failure("Belirtilen ID değerine sahip liste bulunamadı!"); }

            var archiveDate = DateTimeOffset.UtcNow;
            existingList.ArchivedAt = archiveDate;

            var taskCards = await taskCardRepository.GetWhereAsync(x => x.listId == existingList.Id);
            foreach(var taskCard in taskCards)
            {
                taskCard.ArchivedAt = archiveDate;
            }

            await listRepository.Update(existingList);
            await listRepository.SaveAsync();

            var data = req.Id;

            return DataResult<Guid>.Success(data, "Belirtilen ID değerine sahip liste " + existingList.ArchivedAt + " tarihi itibariyle başarıyla arşivlenmiştir!");
        }

        //YARDIMCI METHODLAR

        public async Task<DataResult<List<GetListsByBoardIdResponse>>> GetListByBoardId(GetListsByBoardIdRequest req)
          {
            if (req == null)
            {
                return DataResult<List<GetListsByBoardIdResponse>>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            var allList = await listRepository.GetWhereAsync(x => x.boardId == req.boardId);
            
            if(allList == null)
            {
                return DataResult<List<GetListsByBoardIdResponse>>.Success(new List<GetListsByBoardIdResponse>(), "Henüz bir liste oluşturulmamış!");
            };

            var data = allList.Select(x => new GetListsByBoardIdResponse
            {
                Id = x.Id,
                Name = x.Name,
                boardId = req.boardId,

                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

                DeletedBy = x.DeletedBy,
                DeletedAt = x.DeletedAt,

                ArchivedBy = x.ArchivedBy,
                ArchivedAt = x.ArchivedAt,

            }).ToList();


            return DataResult<List<GetListsByBoardIdResponse>>.Success(data, "Belirtilen panoya ait listeler başarıyla getirildi!");

            }

    }
}
