using Asteron.Business.Abstract.Workspaces;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.WorkspaceTags;
using Asteron.Shared.Models.WorkspaceTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;

namespace Asteron.Business.Concrete.Workspaces
{
    public class WorkspaceTagService(IGenericRepository<WorkspaceTag> workspaceTagRepository) : IWorkspaceTagService
    {
        public async Task<DataResult<List<WorkspaceTagsListDTO>>> GetList()
        {
            var workspaceTags = await workspaceTagRepository.GetAllAsync();

            if(workspaceTags == null)
            {
                return DataResult<List<WorkspaceTagsListDTO>>.Success(new List<WorkspaceTagsListDTO>(),"Henüz etiketiniz yok.");
            };

            var data = workspaceTags.Select(x => new WorkspaceTagsListDTO
            {
                Id = x.Id,
                Name = x.Name,
                workspaceId = x.workspaceId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt

            }).ToList();

            return DataResult<List<WorkspaceTagsListDTO>>.Success(data, "Kayıtlar başarıyla getirildi!");
        }

        public async Task<DataResult<GetWorkspaceTagsByIdResponse>> GetById(GetWorkspaceTagsByIdRequest req)
        {
            var workspaceTag = await workspaceTagRepository.GetByIdAsync(req.id);

            if(workspaceTag == null)
            {
                return DataResult<GetWorkspaceTagsByIdResponse>.Failure($"İlgili ID = {req.id} ile eşleşen kayıt bulunamadı!");
            };

            var data = new GetWorkspaceTagsByIdResponse
            {
                id = workspaceTag.Id,
                Name = workspaceTag.Name,
                workspaceId = workspaceTag.workspaceId,
                CreatedBy = workspaceTag.CreatedBy,
                CreatedAt = workspaceTag.CreatedAt
            };

            return DataResult<GetWorkspaceTagsByIdResponse>.Success(data, "Kayıt başarıyla getirildi!");
        }

        public async Task<DataResult<WorkspaceTagsCreateResponseDTO>> Add(WorkspaceTagsCreateDTO req)
        {
            if (req == null)
            {
                return DataResult<WorkspaceTagsCreateResponseDTO>.Failure("Lütfen ilgili alanları doldurunuz!");
            };

            var newWorkspaceTag = new WorkspaceTag
            {
                Id = Guid.NewGuid(),
                Name = req.Name,
                workspaceId = req.workspaceId,
                CreatedBy = req.CreatedBy,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            await workspaceTagRepository.AddAsync(newWorkspaceTag);
            await workspaceTagRepository.SaveAsync();

            var data = new WorkspaceTagsCreateResponseDTO
            {
                Id = newWorkspaceTag.Id,
                Name = newWorkspaceTag.Name,
                workspaceId = newWorkspaceTag.workspaceId,
                CreatedBy = newWorkspaceTag.CreatedBy,  //ORIGINALLY OWNER DETERMINAION
                CreatedAt = newWorkspaceTag.CreatedAt //DATETIME.UTCNOW
            };

            return DataResult<WorkspaceTagsCreateResponseDTO>.Success(data, "Kayıt başarılı!");
        }
        public async Task<DataResult<WorkspaceTagsUpdateResponseDTO>> Update(WorkspaceTagsUpdateDTO req, GetWorkspaceTagsByIdRequest idReq)
        {
            var existingWorkspaceTag = await workspaceTagRepository.GetByIdAsync(idReq.id);
            if (existingWorkspaceTag == null)
            {
                return DataResult<WorkspaceTagsUpdateResponseDTO>.Failure("Güncellenecek kayıt yanlış veya bulunamadı!");
            }

            existingWorkspaceTag.Name = req.Name;
            existingWorkspaceTag.workspaceId = req.workspaceId;

            await workspaceTagRepository.Update(existingWorkspaceTag);
            await workspaceTagRepository.SaveAsync();

            var data =  new WorkspaceTagsUpdateResponseDTO //ROTATION* CHECK-BACK???
            {
                Id = existingWorkspaceTag.Id,
                Name = existingWorkspaceTag.Name,
                workspaceId = existingWorkspaceTag.workspaceId,
                CreatedBy = existingWorkspaceTag.CreatedBy, //NON-CHANGABLE
                CreatedAt = existingWorkspaceTag.CreatedAt //NON-CHANGABLE
            };

            return DataResult<WorkspaceTagsUpdateResponseDTO>.Success(data,"İlgili kayıt başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetWorkspaceTagsByIdRequest req)
        {
            if(req == null)
            {
                return DataResult<Guid>.Failure("Lütfen ID değeri sağlayınız!");
            }
            await workspaceTagRepository.DeleteAsync(req.id);
            await workspaceTagRepository.SaveAsync();
            var data =  req.id;

            return DataResult<Guid>.Success(data, "İlgili kayıt başarıyla silindi!");
        }

        //YARDIMCI METODLAR

        public async Task<DataResult<List<GetWorkspaceTagsByNameResponse>>> GetListByName(GetWorkspaceTagsByNameRequest req)
        {
            var workspaceTags = await workspaceTagRepository.GetWhereAsync(x => x.Name == req.Name);
            if (workspaceTags == null)
            {
                return DataResult<List<GetWorkspaceTagsByNameResponse>>.Failure("Belirtilen isim için etiket kaydı bulunamadı!");
            }

            var data = workspaceTags.Select(x => new GetWorkspaceTagsByNameResponse
            {
                Id = x.Id,
                workspaceId = x.workspaceId,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,

            }).ToList();

            return DataResult<List<GetWorkspaceTagsByNameResponse>>.Success(data, "Eşleşen kayıt başarıyla getirildi!");
        }
    }
}