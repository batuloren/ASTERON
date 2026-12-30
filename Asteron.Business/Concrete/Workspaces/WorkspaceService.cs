using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.DTOs;
using Asteron.Shared.DTOs.Workspaces;
using Asteron.Shared.Models.Workspaces;
using Asteron.Business.Abstract.Workspaces;
using Asteron.Shared.Results;
using System.Reflection.Metadata.Ecma335;
using Asteron.Business.Abstract.Auth;

namespace Asteron.Business.Concrete.Workspaces
{
    public class WorkspaceService(IGenericRepository<Workspace> repository ,
                                  IGenericRepository<WorkspaceMember> workspaceMemberRepository,
                                  IGenericRepository<Board> boardRepository , 
                                  IGenericRepository<List> listRepository , 
                                  IGenericRepository<TaskCard> taskCardRepository,
                                  ICurrentUserService currentUser) : IWorkspaceService
    {
        public async Task<DataResult<List<WorkspaceListDTO>>> GetList()
        {
            var workspaces = await repository.GetAllAsync();

            var data = workspaces.Select(x => new WorkspaceListDTO
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                ArchivedAt = x.ArchivedAt
            }).ToList();

            return DataResult<List<WorkspaceListDTO>>.Success(data,"Workspace listesi başarıyla getirildi!");
        }

        public async Task<DataResult<GetWorkspaceByIdResponse>> GetByIdAsync(GetWorkspaceByIdRequest req)
        {
            if (req == null || req.id == Guid.Empty)
            {
                return DataResult<GetWorkspaceByIdResponse>.Failure("Geçersiz Workspace ID");
            }

            var workspace = await repository.GetByIdAsync(req.id);

            if (workspace == null)
            {
                return DataResult<GetWorkspaceByIdResponse>.Failure("Belirtilen ID değerine sahip workspace bulunamadı!"); 
            }

            var data = new GetWorkspaceByIdResponse
            {
                Id = workspace.Id,
                Name = workspace.Name,
                Description = workspace.Description,
                CreatedBy = workspace.CreatedBy,
                CreatedAt = workspace.CreatedAt,
                ArchivedAt = workspace.ArchivedAt
            };

            return DataResult<GetWorkspaceByIdResponse>.Success(data, "Workspace başarıyla getirildi!");
        }

        public async Task<DataResult<WorkspacesCreateResponseDTO>> AddAsync(WorkspaceCreateDTO req)
        {
            var workspace = new Workspace
            {
                Id = Guid.NewGuid(),
                Name = req.Name,
                Description = req.Description,
                CreatedBy = currentUser.UserId,
                CreatedAt = DateTimeOffset.UtcNow,
                ArchivedAt = null,
            };

            await repository.AddAsync(workspace);
            await repository.SaveAsync();

            var data = new WorkspacesCreateResponseDTO 
            { 
                Id = workspace.Id, 
                Name =  workspace.Name, 
                Description = workspace.Description, 
                CreatedBy = workspace.CreatedBy, 
                CreatedAt = workspace.CreatedAt 
            };

            return DataResult<WorkspacesCreateResponseDTO>.Success(data, "Workspace başarıyla oluşturuldu!");
        }

        public async Task<DataResult<WorkspacesUpdateResponseDTO>> Update(GetWorkspaceByIdRequest idReq, WorkspaceUpdateDTO req)
        {
            var workspace = await repository.GetByIdAsync(idReq.id);

            if (workspace == null)
            {
                return DataResult<WorkspacesUpdateResponseDTO>.Failure("Belirtilen ID değerine sahip workspace bulunamadı!");
            };

            workspace.Name = req.Name;
            workspace.Description = req.Description;
            workspace.ArchivedAt = req.ArchivedAt;

            await repository.Update(workspace);
            await repository.SaveAsync();

            var data = new WorkspacesUpdateResponseDTO 
            { 
                Name = req.Name , 
                ArchivedAt = req.ArchivedAt , 
                Description = req.Description
            };

            return DataResult<WorkspacesUpdateResponseDTO>.Success(data, "Workspace başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> DeleteAsync(GetWorkspaceByIdRequest req)
        {
            var workspace = await repository.GetByIdAsync(req.id);
            if (workspace == null)
            {
                DataResult<Guid>.Failure("Belirtilen ID değerine sahip workspace bulunamadı!");
            };

            await repository.DeleteAsync(req.id);
            await repository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "Workspace başarıyla silindi!");

        }

        public async Task<DataResult<Guid>> ArchiveAsync(GetWorkspaceByIdRequest req)
        {
            var workspace = await repository.GetByIdAsync(req.id);
            if(workspace == null) { return DataResult<Guid>.Failure("Belirtilen ID değerine sahip çalışma alanı bulunamadı!"); }

            var archiveDate = DateTimeOffset.UtcNow;

            workspace.ArchivedAt = archiveDate;

            var boards = await boardRepository.GetWhereAsync(x => x.workspaceId == workspace.Id);

            foreach (var board in boards)
            {
                board.ArchivedAt = archiveDate;

                var lists = await listRepository.GetWhereAsync(x => x.boardId == board.Id);

                foreach(var list in lists)
                {
                    list.ArchivedAt = archiveDate;

                    var taskCards = await taskCardRepository.GetWhereAsync(x => x.listId == list.Id);

                    foreach(var taskCard in taskCards)
                    {
                        taskCard.ArchivedAt = archiveDate;
                    }
                }
            }
            
            await repository.Update(workspace);
            await repository.SaveAsync();

            var data = req.id;

            return DataResult<Guid>.Success(data, "İlgili ID numarasına sahip çalışma alanı "+workspace.ArchivedAt+" tarihi itibariyle arşivlenmiştir!");
        }

        //YARDIMCI METODLAR


        //USER'E AIT OLAN WORKSPACELERI LISTELEME
        public async Task<DataResult<List<GetWorkspacesByUserIdResponse>>> GetByUserIdAsync(GetWorkspacesByUserIdRequest req)
        {
            if (req == null || req.userId == Guid.Empty)
            {
                return DataResult<List<GetWorkspacesByUserIdResponse>>.Failure("Belirtilen kullanıcı ID değeri geçersiz!");
            };

            var workspace = await repository.GetWhereAsync(x => x.CreatedBy == req.userId);

            if (workspace == null || !workspace.Any())
            {
                return DataResult<List<GetWorkspacesByUserIdResponse>>.Success(
                    new List<GetWorkspacesByUserIdResponse>(),
                    "Kullanıcıya ait henüz bir Workspace bulunmuyor!"
                    );
            };

            var data = workspace.Select(x => new GetWorkspacesByUserIdResponse
            {
                workspaceId = x.Id, //REVİZE
                Name = x.Name,
                Description = x.Description,
                CreatedAt = x.CreatedAt,
                ArchivedAt = x.ArchivedAt
            }).ToList();

            return DataResult<List<GetWorkspacesByUserIdResponse>>.Success(data, "İlgili kullanıcıya ait workspaceler getirildi!");
        }

        public async Task<DataResult<List<WorkspaceListDTO>>> GetMyWorkspaces()
        {
            var myWorkspaces = await repository.GetWhereAsync(x => x.CreatedBy == currentUser.UserId);

            var response = myWorkspaces.Select(x => new WorkspaceListDTO
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedAt = x.CreatedAt,
                CreatedBy = x.CreatedBy,
                ArchivedAt = x.ArchivedAt,            
            }).ToList();

            return DataResult<List<WorkspaceListDTO>>.Success(response, "Kullanıcıya ait kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<List<WorkspaceListDTO>>> GetSharedWorkspaces()
        {
            var workspaceMembers = await workspaceMemberRepository.GetWhereAsync(x => x.userId == currentUser.UserId);

            var workspaceIds = workspaceMembers.Select(x => x.workspaceId).Distinct().ToList();

            var workspaces = await repository.GetWhereAsync(x => workspaceIds.Contains(x.Id));

            List<WorkspaceListDTO> sharedWorkspaces = workspaces.Select(x => new WorkspaceListDTO
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                ArchivedAt = x.ArchivedAt,

            }).ToList();

            return DataResult<List<WorkspaceListDTO>>.Success(sharedWorkspaces, "Paylaşılan çalışma alanları başarıyla getirildi!");
        }
    }
}
