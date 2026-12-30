using Asteron.Business.Abstract.Boards;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.BoardTags;
using Asteron.Shared.Models.BoardTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Concrete.Boards
{
    public class BoardTagService(IGenericRepository<BoardTag> boardTagRepository) : IBoardTagService
    {
        public async Task<DataResult<List<BoardTagsListDTO>>> GetList()
        {
            var boardTags = await boardTagRepository.GetAllAsync();

            if (boardTags.Count == 0)
            {
                return DataResult<List<BoardTagsListDTO>>.Success(new List<BoardTagsListDTO>() ,"Henüz etiket yok.");
            };

            var data = boardTags.Select(x => new BoardTagsListDTO
            {
                Id = x.Id,
                Name = x.Name,
                boardId = x.boardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt

            }).ToList();

            return DataResult<List<BoardTagsListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetBoardTagsByIdResponse>> GetById(GetBoardTagsByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<GetBoardTagsByIdResponse>.Failure("Belirtilen ID yanlış veya eksik!");
            };

            var boardTag = await boardTagRepository.GetByIdAsync(req.id);

            if(boardTag == null)
            {
                return DataResult<GetBoardTagsByIdResponse>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!");
            }

            var data = new GetBoardTagsByIdResponse
            {

                Name = boardTag.Name,
                boardId = boardTag.boardId,
                CreatedBy = boardTag.CreatedBy,
                CreatedAt = boardTag.CreatedAt
            };

            return DataResult<GetBoardTagsByIdResponse>.Success(data, "Kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<BoardTagsCreateResponseDTO>> Add(BoardTagsCreateDTO req)
        {
            if(req == null)
            {
                return DataResult<BoardTagsCreateResponseDTO>.Failure("Geçersiz format. Lütfen tüm alanları doldurunuz!");
            };

            var newBoardTag = new BoardTag
            {
                Id = Guid.NewGuid(),
                Name = req.Name,
                boardId = req.boardId,
                CreatedBy = req.CreatedBy,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            await boardTagRepository.AddAsync(newBoardTag);
            await boardTagRepository.SaveAsync();

            var data = new BoardTagsCreateResponseDTO
            {
                Id = newBoardTag.Id,
                Name = newBoardTag.Name,
                boardId = newBoardTag.boardId,
                CreatedBy = newBoardTag.CreatedBy,  //ORIGINALLY OWNER DETERMINAION
                CreatedAt = newBoardTag.CreatedAt //DATETIME.UTCNOW
            };

            return DataResult<BoardTagsCreateResponseDTO>.Success(data, "Kayıt başarıyla oluşturuldu!");
        }
        public async Task<DataResult<BoardTagsUpdateResponseDTO>> Update(BoardTagsUpdateDTO req, GetBoardTagsByIdRequest reqId)
        {
            if(reqId == null)
            {
                return DataResult<BoardTagsUpdateResponseDTO>.Failure("Geçersiz veya yanlış ID formatı!");
            };

            var existingBoardTag = await boardTagRepository.GetByIdAsync(reqId.id);

            if (existingBoardTag == null)
            {
                return DataResult<BoardTagsUpdateResponseDTO>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!");
            };

            existingBoardTag.Name = req.Name;
            existingBoardTag.boardId = req.boardId;

            await boardTagRepository.Update(existingBoardTag);
            await boardTagRepository.SaveAsync();

            var data = new BoardTagsUpdateResponseDTO //ROTATION* CHECK-BACK???
            {
                Id = existingBoardTag.Id,
                Name = existingBoardTag.Name,
                boardId = existingBoardTag.boardId,
                CreatedBy = existingBoardTag.CreatedBy, //NON-CHANGABLE
                CreatedAt = existingBoardTag.CreatedAt //NON-CHANGABLE
            };

            return DataResult<BoardTagsUpdateResponseDTO>.Success(data, "Kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetBoardTagsByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<Guid>.Failure("Geçersiz veya yanlış ID formatı!");
            };

            await boardTagRepository.DeleteAsync(req.id);
            await boardTagRepository.SaveAsync();
            var data = req.id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        //YARDIMCI METODLAR

        public async Task<DataResult<List<GetBoardTagsByNameResponse>>> GetListByName(GetBoardTagsByNameRequest req)
        {
            if(req == null)
            {
                return DataResult<List<GetBoardTagsByNameResponse>>.Failure("Geçersiz veya yanlış ID formatı!");
            }

            var boardTags = await boardTagRepository.GetWhereAsync(x => x.Name == req.Name);

            if (boardTags == null)
            {
                return DataResult<List<GetBoardTagsByNameResponse>>.Failure("Belirtilen Board için kullanıcı kaydı bulunamadı!");
            };

            var data = boardTags.Select(x => new GetBoardTagsByNameResponse
            {
                Id = x.Id,
                boardId = x.boardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

            }).ToList();

            return DataResult<List<GetBoardTagsByNameResponse>>.Success(data, "İlgili panoya ait etiketler başarıyla getirildi!");
        }
    }
}
