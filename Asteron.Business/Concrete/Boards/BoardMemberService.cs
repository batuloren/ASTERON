using Asteron.Business.Abstract.Auth;
using Asteron.Business.Abstract.Boards;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.BoardMembers;
using Asteron.Shared.DTOs.Boards;
using Asteron.Shared.Models.BoardMembers;
using Asteron.Shared.Models.Boards;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.Boards
{
    public class BoardMemberService(IGenericRepository<BoardMembers> BoardMemberRepository ,ICurrentUserService currentUser) : IBoardMemberService
    {
        public async Task<DataResult<List<BoardMembersListDTO>>> GetList()
        {
            var BoardMembers = await BoardMemberRepository.GetAllAsync();

            if(BoardMembers.Count == 0)
            {
                return DataResult<List<BoardMembersListDTO>>.Success(new List<BoardMembersListDTO>(), "Henüz kayıt bulunamadı!");
            };

            var data = BoardMembers.Select(x => new BoardMembersListDTO
            {
                Id = x.Id,
                userId = x.userId,
                boardId = x.boardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt

            }).ToList();

            return DataResult<List<BoardMembersListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetBoardMembersByIdResponse>> GetById(GetBoardMembersByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<GetBoardMembersByIdResponse>.Failure("Lütfen geçerli ID giriniz!");
            }
            ;

            var BoardMember = await BoardMemberRepository.GetByIdAsync(req.id);

            if (BoardMember == null)
            {
                return DataResult<GetBoardMembersByIdResponse>.Failure("Kayıt bulunamadı!");
            };

            var data = new GetBoardMembersByIdResponse
            {
                Id = BoardMember.Id,
                userId = BoardMember.userId,
                boardId = BoardMember.boardId,
                CreatedBy = BoardMember.CreatedBy,
                CreatedAt = BoardMember.CreatedAt
            };

            return DataResult<GetBoardMembersByIdResponse>.Success(data,"İlgili kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<BoardMembersCreateResponseDTO>> Add(BoardMembersCreateDTO req)
        {
            if(req == null)
            {
                return DataResult<BoardMembersCreateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };

            var newBoardMember = new BoardMembers
            {
                Id = Guid.NewGuid(),
                userId = req.userId,
                boardId = req.boardId,
                CreatedBy = currentUser.UserId,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await BoardMemberRepository.AddAsync(newBoardMember);
            await BoardMemberRepository.SaveAsync();

            var data = new BoardMembersCreateResponseDTO
            {
                Id = newBoardMember.Id,
                userId = newBoardMember.userId,
                boardId = newBoardMember.boardId,
                CreatedBy = newBoardMember.CreatedBy,  //ORIGINALLY OWNER DETERMINAION
                CreatedAt = newBoardMember.CreatedAt //DATETIME.UTCNOW
            };

            return DataResult<BoardMembersCreateResponseDTO>.Success(data, "Kayıt başarıyla olutşuruldu!");

        }
        public async Task<DataResult<BoardMembersUpdateResponseDTO>> Update(BoardMembersUpdateDTO req, GetBoardMembersByIdRequest id)
        {
            if (id == null)
            {
                return DataResult<BoardMembersUpdateResponseDTO>.Failure($"Belirtilen ID = {id.id} ile eşleşen kayıt bulunamadı!");
            }
            ;

            if (req == null)
            {
                return DataResult<BoardMembersUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            }
            ;

            var existingBoardMember = await BoardMemberRepository.GetByIdAsync(id.id);
            if (existingBoardMember == null)
            {
                return DataResult<BoardMembersUpdateResponseDTO>.Failure("İlgili kayıt bulunamadı!");
            };

            existingBoardMember.userId = req.userId;
            existingBoardMember.boardId = req.boardId;

            await BoardMemberRepository.Update(existingBoardMember);
            await BoardMemberRepository.SaveAsync();

            var data = new BoardMembersUpdateResponseDTO //ROTATION* CHECK-BACK???
            {
                Id = existingBoardMember.Id,
                userId = existingBoardMember.userId,
                boardId = existingBoardMember.boardId,
                CreatedBy = existingBoardMember.CreatedBy, //NON-CHANGABLE
                CreatedAt = existingBoardMember.CreatedAt //NON-CHANGABLE
            };

            return DataResult<BoardMembersUpdateResponseDTO>.Success(data,"Kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetBoardMembersByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<Guid>.Failure("Lütfen geçerli ID giriniz!");
            };

            await BoardMemberRepository.DeleteAsync(req.id);
            await BoardMemberRepository.SaveAsync();
            var data = req.id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        //YARDIMCI METODLAR

        public async Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetListByBoardId(GetBoardMembersByBoardIdRequest req)
        {
            var BoardMembers = await BoardMemberRepository.GetWhereAsync(x => x.boardId == req.boardId);
            if (BoardMembers == null)
            {
                return DataResult<List<GetBoardMembersByBoardIdResponse>>.Failure("Belirtilen Board için kullanıcı kaydı bulunamadı!");
            }

            var data = BoardMembers.Select(x => new GetBoardMembersByBoardIdResponse
            {
                userId = x.userId,
                boardId = x.boardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

            }).ToList();

            return DataResult<List<GetBoardMembersByBoardIdResponse>>.Success(data, "İlgili Board üyeleri başarıyla getirildi!");
        }

        public async Task<DataResult<List<GetBoardMembersByBoardIdResponse>>> GetMyMembershipsAsync()
        {
            var userId = currentUser.UserId;

            var boardMembers = await BoardMemberRepository.GetWhereAsync(
                x => x.userId == userId
            );

            var data = boardMembers.Select(x =>
                new GetBoardMembersByBoardIdResponse
                {
                    userId = x.userId,
                    boardId = x.boardId,
                    CreatedBy = x.CreatedBy,
                    CreatedAt = x.CreatedAt
                }).ToList();

            return DataResult<List<GetBoardMembersByBoardIdResponse>>.Success(
                data,
                "Kullanıcının Board üyelikleri başarıyla getirildi!"
            );
        }
    }
}

