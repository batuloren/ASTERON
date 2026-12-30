using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.DTOs.Boards;
using Asteron.Shared.Models.Boards;
using System.Net.Http.Headers;
using Asteron.Business.Abstract.Boards;
using Asteron.Shared.Models.BoardMembers;
using Asteron.Shared.Results;
using Asteron.Business.Abstract.Auth;

namespace Asteron.Business.Concrete.Boards
{
    public class BoardService(IGenericRepository<Board> boardRepository,
                              IGenericRepository<List> listRepository,
                              IGenericRepository<TaskCard> taskCardRepository,
                              ICurrentUserService currentUser) : IBoardService
    {
        public async Task<DataResult<List<BoardListDTO>>> GetAllList()
        {
            var boards = await boardRepository.GetAllAsync();

            if(boards.Count == 0)
            {
                return DataResult<List<BoardListDTO>>.Success(new List<BoardListDTO>(), "Henüz panonuz yok!");
            };

            var data = boards.Select(x => new BoardListDTO
            {
                Id = x.Id,
                workspaceId = x.workspaceId,
                Name = x.Name,
                Description = x.Description,
                Position = x.Position,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                ArchivedAt = x.ArchivedAt,

            }).ToList();

            return DataResult<List<BoardListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");

        }

        public async Task<DataResult<GetBoardByIdResponse>> GetByIdAsync(GetBoardByIdRequest req)
        {
           var existing = await boardRepository.GetByIdAsync(req.id);
            if (existing == null)
            {
                return DataResult<GetBoardByIdResponse>.Failure($"İlgili ID = {req.id} ile eşleşen kayıt bulunamadı!");
            }
           var data = new GetBoardByIdResponse {
               Id = existing.Id,
               workspaceId = existing.workspaceId,
               Name = existing.Name,
               Description = existing.Description,
               Position = existing.Position,
               CreatedBy = existing.CreatedBy,
               CreatedAt = existing.CreatedAt,
               ArchivedAt = existing.ArchivedAt,
           };

            return DataResult<GetBoardByIdResponse>.Success(data, "Kayıt başarıyla getirildi!");

        }

        public async Task<DataResult<List<GetBoardsByWorkspaceIdResponse>>> GetListByWorkspace(GetBoardsByWorkspaceIdRequest req)
        {
          var boards = await boardRepository.GetWhereAsync(x => x.workspaceId == req.workspaceId);

            if(boards.Count == 0)
            {
                return DataResult<List<GetBoardsByWorkspaceIdResponse>>.Success(new List<GetBoardsByWorkspaceIdResponse>(), "Bu çalışma alanında henüz pano yok.");
            };

            var data = boards.Select(x => new GetBoardsByWorkspaceIdResponse
            {
               Id = x.Id,
               workspaceId = x.workspaceId,
               Name = x.Name,
               Description = x.Description,
               Position = x.Position,
               CreatedBy = x.CreatedBy,
               CreatedAt = x.CreatedAt,
               ArchivedAt = x.ArchivedAt,

            }).ToList();

            return DataResult<List<GetBoardsByWorkspaceIdResponse>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<BoardCreateResponseDTO>> AddAsync(BoardCreateDTO req)
        {
            if(req == null)
            {
                return DataResult<BoardCreateResponseDTO>.Failure("Lütfen ilgili alanları doldurunuz!");    
            };

           var board = new Board { 
               Id = Guid.NewGuid(),
               workspaceId = req.workspaceId,
               Name = req.Name,
               Description = req.Description,
               Position = req.Position,
               CreatedBy = currentUser.UserId,
               CreatedAt = DateTimeOffset.UtcNow,
               ArchivedAt = null,
           };

            await boardRepository.AddAsync(board);
            await boardRepository.SaveAsync();

            var response = new BoardCreateResponseDTO
            {
                Id = board.Id,
                workspaceId = board.workspaceId,
                Name = board.Name,
                Description = board.Description,
                Position = board.Position,
                CreatedBy = board.CreatedBy,
                CreatedAt = board.CreatedAt,
                ArchivedAt = board.ArchivedAt,
            };

            return DataResult<BoardCreateResponseDTO>.Success(response, "Kayıt başarıyla oluşturuldu!"); 
        }

        public async Task<DataResult<BoardUpdateResponseDTO>> Update(BoardUpdateDTO req , GetBoardByIdRequest idReq)
        {

            if (idReq == null)
            {
                return DataResult<BoardUpdateResponseDTO>.Failure($"Belirtilen ID = {idReq.id} ile eşleşen kayıt bulunamadı!");
            };

            if (req == null)
            {
                return DataResult<BoardUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };
            
            var existing = await boardRepository.GetByIdAsync(idReq.id);

            if (existing == null)
            {
                return DataResult<BoardUpdateResponseDTO>.Failure($"Belirtilen ID = {idReq.id} ile eşleşen kayıt bulunamadı!");
            };
            
            existing.workspaceId = req.workspaceId;
            existing.Name = req.Name;
            existing.Description = req.Description;
            existing.Position = req.Position;
            existing.ArchivedAt = req.ArchivedAt;

            await boardRepository.Update(existing);
            await boardRepository.SaveAsync();

            var response = new BoardUpdateResponseDTO
            {
                Id = existing.Id,
                workspaceId = existing.workspaceId,
                Name = existing.Name,
                Description = existing.Description,
                Position = existing.Position,
                ArchivedAt = existing.ArchivedAt,
            };

            return DataResult<BoardUpdateResponseDTO>.Success(response,"İlgili kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetBoardByIdRequest req)
        {
            var existing = await boardRepository.GetByIdAsync (req.id);
            if (existing == null)
            {
                return DataResult<Guid>.Failure("Belirtilen ID'ye sahip pano bulunamadı!");
            }

            await boardRepository.DeleteAsync(req.id);
            await boardRepository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "İlgili kayıt başarıyla silindi!");
        }

        public async Task<DataResult<Guid>> ArchiveAsync(GetBoardByIdRequest req)
        {
            var existingBoard = await boardRepository.GetByIdAsync(req.id);
            if(existingBoard == null) { return DataResult<Guid>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!"); }

            var archiveDate = DateTimeOffset.UtcNow;
            existingBoard.ArchivedAt = archiveDate;

            var lists = await listRepository.GetWhereAsync(x => x.boardId == existingBoard.Id);

            foreach(var list in lists)
            {
                list.ArchivedAt = archiveDate;

                var taskCards = await taskCardRepository.GetWhereAsync(x => x.listId == list.Id);

                foreach(var taskCard in taskCards)
                {
                    taskCard.ArchivedAt = archiveDate;
                }
            }

            await boardRepository.Update(existingBoard);
            await boardRepository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "İlgili kayıt " + existingBoard.ArchivedAt + " tarihi itibariyle başarıyla arşivlenmiştir!");
        }
    }
}
