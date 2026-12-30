using Asteron.Business.Abstract.Auth;
using Asteron.Business.Abstract.Boards;
using Asteron.Business.Abstract.TaskCards;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.Lists;
using Asteron.Shared.DTOs.TaskCardMembers;
using Asteron.Shared.Models.TaskCardMembers;
using Asteron.Shared.Models.TaskCards;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.TaskCards
{
    public class TaskCardMemberService(IGenericRepository<TaskCardMember> TaskCardMemberRepository , ICurrentUserService currentUser) : ITaskCardMemberService
    {
        public async Task<DataResult<List<TaskCardMembersListDTO>>> GetList()
        {
            var TaskCardMembers = await TaskCardMemberRepository.GetAllAsync();

            if(TaskCardMembers == null)
            {
                return DataResult<List<TaskCardMembersListDTO>>.Success(new List<TaskCardMembersListDTO>(), "Henüz kayıt eklenmemiş.");
            };

            var data = TaskCardMembers.Select(x => new TaskCardMembersListDTO
            {
                Id = x.Id,
                userId = x.userId,
                taskCardId = x.taskCardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt

            }).ToList();

            return DataResult<List<TaskCardMembersListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetTaskCardMembersByIdResponse>> GetById(GetTaskCardMembersByIdRequest reqId)
        {
            if (reqId == null)
            {
                return DataResult<GetTaskCardMembersByIdResponse>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            }

            var TaskCardMember = await TaskCardMemberRepository.GetByIdAsync(reqId.Id);

            if(TaskCardMember == null)
            {
                return DataResult<GetTaskCardMembersByIdResponse>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!");
            };

            var data = new GetTaskCardMembersByIdResponse
            {
                userId = TaskCardMember.userId,
                taskCardId = TaskCardMember.taskCardId,
                CreatedBy = TaskCardMember.CreatedBy,
                CreatedAt = TaskCardMember.CreatedAt
            };

            return DataResult<GetTaskCardMembersByIdResponse>.Success(data, "İlgili kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<TaskCardMembersCreateResponseDTO>> Add(TaskCardMembersCreateDTO req)
        {
            if (req == null)
            {
                return DataResult<TaskCardMembersCreateResponseDTO>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            }

            var newTaskCardMember = new TaskCardMember
            {
                Id = Guid.NewGuid(),
                userId = req.userId,
                taskCardId = req.taskCardId,
                CreatedBy = currentUser.UserId,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            await TaskCardMemberRepository.AddAsync(newTaskCardMember);
            await TaskCardMemberRepository.SaveAsync();

            var data = new TaskCardMembersCreateResponseDTO
            {
                Id = newTaskCardMember.Id,
                userId = newTaskCardMember.userId,
                taskCardId = newTaskCardMember.taskCardId,
                CreatedBy = newTaskCardMember.CreatedBy,  
                CreatedAt = newTaskCardMember.CreatedAt
            };

            return DataResult<TaskCardMembersCreateResponseDTO>.Success(data, "Kayıt başarıyla oluşturuldu!");
        }
        public async Task<DataResult<TaskCardMembersUpdateResponseDTO>> Update(TaskCardMembersUpdateDTO req, GetTaskCardMembersByIdRequest reqId)
        {
            if (reqId == null)
            {
                return DataResult<TaskCardMembersUpdateResponseDTO>.Failure($"Belirtilen ID = {reqId.Id} ile eşleşen kayıt bulunamadı!");
            };
            

            if (req == null)
            {
                return DataResult<TaskCardMembersUpdateResponseDTO>.Failure("Lütfen tüm alanları doldurunuz!");
            };
            
            var existingTaskCardMember = await TaskCardMemberRepository.GetByIdAsync(reqId.Id);

            if (existingTaskCardMember == null)
            {
                return DataResult<TaskCardMembersUpdateResponseDTO>.Failure("Belirtilen ID ile eşleşen kayıt bulunamadı!");
            };

            existingTaskCardMember.userId = req.userId;
            existingTaskCardMember.taskCardId = req.taskCardId;

            await TaskCardMemberRepository.Update(existingTaskCardMember);
            await TaskCardMemberRepository.SaveAsync();

            var data = new TaskCardMembersUpdateResponseDTO
            {
                Id = existingTaskCardMember.Id,
                userId = existingTaskCardMember.userId,
                taskCardId = existingTaskCardMember.taskCardId,
                CreatedBy = existingTaskCardMember.CreatedBy, 
                CreatedAt = existingTaskCardMember.CreatedAt 
            };

            return DataResult<TaskCardMembersUpdateResponseDTO>.Success(data,"Kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetTaskCardMembersByIdRequest req)
        {
            if (req == null)
            {
                return DataResult<Guid>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };
            
            await TaskCardMemberRepository.DeleteAsync(req.Id);
            await TaskCardMemberRepository.SaveAsync();

            var data = req.Id;

            return DataResult<Guid>.Success(data, "Kayıt başarıyla silindi!");
        }

        //YARDIMCI METODLAR

        public async Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetListByTaskCardId(GetTaskCardMembersByTaskCardIdRequest req)
        {
            if (req == null)
            {
                return DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>.Failure("Geçersiz ID formatı. Eksik veya yanlış isteği kontrol edin!");
            };

            var TaskCardMembers = await TaskCardMemberRepository.GetWhereAsync(x => x.taskCardId == req.taskCardId);

            if (TaskCardMembers == null)
            {
                return DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>.
                    Success( new List<GetTaskCardMembersByTaskCardIdResponse>(), "Belirtilen TaskCard için kullanıcı kaydı bulunamadı!");
            }

            var data = TaskCardMembers.Select(x => new GetTaskCardMembersByTaskCardIdResponse
            {
                userId = x.userId,
                taskCardId = x.taskCardId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

            }).ToList();

            return DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>.Success(data, "İlgili kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>> GetMyMembershipsAsync()
        {
            var userId = currentUser.UserId;

            var TaskCardMembers = await TaskCardMemberRepository.GetWhereAsync(
                x => x.userId == userId
            );

            var data = TaskCardMembers.Select(x =>
                new GetTaskCardMembersByTaskCardIdResponse
                {
                    userId = x.userId,
                    taskCardId = x.taskCardId,
                    CreatedBy = x.CreatedBy,
                    CreatedAt = x.CreatedAt
                }).ToList();

            return DataResult<List<GetTaskCardMembersByTaskCardIdResponse>>.Success(
                data,
                "Kullanıcının Workspace üyelikleri başarıyla getirildi!"
            );
        }
    }
}