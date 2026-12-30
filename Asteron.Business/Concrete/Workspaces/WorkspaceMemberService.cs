using Asteron.Business.Abstract.Workspaces;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.WorkspaceMembers;
using Asteron.Shared.Models.WorkspaceMembers;
using Asteron.Shared.Models.Workspaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;
using Asteron.Business.Abstract.Auth;

namespace Asteron.Business.Concrete.Workspaces
{
    public class WorkspaceMemberService(IGenericRepository<WorkspaceMember> workspaceMemberRepository , ICurrentUserService currentUser) : IWorkspaceMemberService
    {
        public async Task<DataResult<List<WorkspaceMembersListDTO>>> GetList()
        {
            var workspaceMembers = await workspaceMemberRepository.GetAllAsync();

            if (workspaceMembers == null)
            {
                return DataResult<List<WorkspaceMembersListDTO>>.Success(new List<WorkspaceMembersListDTO>(), "Kayıt bulunamadı!");
            };
            var data = workspaceMembers.Select(x => new WorkspaceMembersListDTO
            {
                Id = x.Id,
                userId = x.userId,
                workspaceId = x.workspaceId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt

            }).ToList();

            return DataResult<List<WorkspaceMembersListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetWorkspaceMembersByIdResponse>> GetById(GetWorkspaceMembersByIdRequest req)
        {
            var workspaceMember = await workspaceMemberRepository.GetByIdAsync(req.Id);

            if(workspaceMember == null)
            {
                return DataResult<GetWorkspaceMembersByIdResponse>.Failure("Belirtilen ID değerine sahip workspace üyesi bulunamadı!");
            };

            var data = new GetWorkspaceMembersByIdResponse { 
                
                Id = workspaceMember.Id,
                userId = workspaceMember.userId, 
                workspaceId  = workspaceMember.workspaceId,
                CreatedBy = workspaceMember.CreatedBy,
                CreatedAt = workspaceMember.CreatedAt
            };

            return DataResult<GetWorkspaceMembersByIdResponse>.Success(data,"İlgili kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<WorkspaceMembersCreateResponseDTO>> Add(WorkspaceMembersCreateDTO req)
        {
            if(req == null)
            {
                return DataResult<WorkspaceMembersCreateResponseDTO>.Failure("Lütfen gerekli alanları doldurunuz!");
            };

            var newWorkspaceMember = new WorkspaceMember
            {
                Id = Guid.NewGuid(),
                userId = req.userId,
                workspaceId = req.workspaceId,
                CreatedBy = currentUser.UserId,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await workspaceMemberRepository.AddAsync(newWorkspaceMember);
            await workspaceMemberRepository.SaveAsync();

            var data = new WorkspaceMembersCreateResponseDTO
            {
                Id = newWorkspaceMember.Id,
                userId = newWorkspaceMember.userId,
                workspaceId = newWorkspaceMember.workspaceId,
                CreatedBy= newWorkspaceMember.CreatedBy,  
                CreatedAt = newWorkspaceMember.CreatedAt 
            };

            return DataResult<WorkspaceMembersCreateResponseDTO>.Success(data,$"Workspace members kaydı başarıyla oluşturuldu. ID = {data.Id}.");
            
        }
        public async Task<DataResult<WorkspaceMembersUpdateResponseDTO>> Update(WorkspaceMembersUpdateDTO req , GetWorkspaceMembersByIdRequest idReq)
        {
            var existingWorkspaceMember = await workspaceMemberRepository.GetByIdAsync(idReq.Id);
            if (existingWorkspaceMember == null)
            {
                return DataResult<WorkspaceMembersUpdateResponseDTO>.Failure($"Belirtilen ID : {idReq.Id} değeri ile eşleşen kayıt bulunamadı!");
            };

            existingWorkspaceMember.userId = req.userId;
            existingWorkspaceMember.workspaceId = req.workspaceId;

            await workspaceMemberRepository.Update(existingWorkspaceMember);
            await workspaceMemberRepository.SaveAsync();

            var data =  new WorkspaceMembersUpdateResponseDTO
            {
                Id = existingWorkspaceMember.Id,
                userId = existingWorkspaceMember.userId,
                workspaceId = existingWorkspaceMember.workspaceId,
                CreatedBy = existingWorkspaceMember.CreatedBy,
                CreatedAt = existingWorkspaceMember.CreatedAt
            };

            return DataResult<WorkspaceMembersUpdateResponseDTO>.Success(data, "İlgili kayıt başarıyla güncellendi!");
        }
        
        public async Task<DataResult<Guid>> Delete(GetWorkspaceMembersByIdRequest req)
        {
            await workspaceMemberRepository.DeleteAsync(req.Id);
            await workspaceMemberRepository.SaveAsync();
            var data = req.Id;

            return DataResult<Guid>.Success(data, $"Belirtilen ID = {req.Id} değerine sahip kayıt silindi!");
        }

        //YARDIMCI METODLAR

        public async Task<DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>> GetListByWorkspaceId(GetWorkspaceMembersByWorkspaceIdRequest req)
        {
            var workspaceMembers = await workspaceMemberRepository.GetWhereAsync(x => x.workspaceId == req.workspaceId);
            if (workspaceMembers == null)
            {
                return DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>.Failure("Belirtilen Workspace için kullanıcı kaydı bulunamadı!");
            };

            var data = workspaceMembers.Select(x => new GetWorkspaceMembersByWorkspaceIdResponse
            {
                Id = x.Id,
                userId = x.userId,
                workspaceId = x.workspaceId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

            }).ToList();

           /* data.Add(new GetWorkspaceMembersByWorkspaceIdResponse { userId = data.First().CreatedBy, workspaceId = req.workspaceId }); --> Yönetici Ekleme. */

            return DataResult<List<GetWorkspaceMembersByWorkspaceIdResponse>>.Success(data, "İlgili Workspace'nin üyeleri başarıyla getirildi!");
        }

        public async Task<DataResult<List<WorkspaceMembersListDTO>>> GetMyMembershipsAsync()
        {
            var userId = currentUser.UserId;

            var workspaceMembers = await workspaceMemberRepository.GetWhereAsync(
                x => x.userId == userId
            );

            var data = workspaceMembers.Select(x =>
                new WorkspaceMembersListDTO
                {
                    userId = x.userId,
                    workspaceId = x.workspaceId,
                    CreatedBy = x.CreatedBy,
                    CreatedAt = x.CreatedAt
                }).ToList();

            return DataResult<List<WorkspaceMembersListDTO>>.Success(
                data,
                "Kullanıcının Workspace üyelikleri başarıyla getirildi!"
            );
        }
    }
}
