using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Models.User;
using Asteron.Shared.DTOs.Users;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Net.Http.Headers;
using Asteron.Business.Abstract.Users;
using Asteron.Shared.Results;

namespace Asteron.Business.Concrete.User
{
    public class UserService(IGenericRepository<Users> userRepository) : IUserService
    {
        public async Task<DataResult<GetUserByIdResponse>> GetByIdAsync(GetUserByIdRequest req)
        {
          if (req == null)
            {
                return DataResult<GetUserByIdResponse>.Failure("Lütfen ID Formatını doğru giriniz!");
            }

          var existingUser = await userRepository.GetByIdAsync(req.userId);

          if (existingUser == null)
            {
                return DataResult<GetUserByIdResponse>.Failure("Belirtilen ID Numarasına sahip kullanıcı bulunamadı!");
            }
          
               var data = new GetUserByIdResponse 
               { 
                   FullName = existingUser.FullName, 
                   Email = existingUser.Email,
                   IsActive = existingUser.IsActive,
               };

            return DataResult<GetUserByIdResponse>.Success(data,"Kullanıcı başarıyla bulundu!");
        }

        public async Task<DataResult<List<UsersListDTO>>> GetListAsync()
        {
            var existingUserList = await userRepository.GetAllAsync();
            if (existingUserList == null)
            {
                return DataResult<List<UsersListDTO>>.Success(new List<UsersListDTO>(),"Sistem üzerinde kullanıcı bulunmuyor.");
            }

            var data = existingUserList.Select(x => new UsersListDTO
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                IsActive =x.IsActive,
                CreatedAt = x.CreatedAt,

            }).ToList();

            return DataResult<List<UsersListDTO>>.Success(data, "Kullanıcı listesi başarıyla getirildi!");
        }

        public async Task<DataResult<Guid>> Add(UserCreateDTO req)
        {
            var user = new Users
            {
                Id = Guid.NewGuid(),
                FullName = req.FullName,
                Email = req.Email,
                PasswordHash = req.PasswordHash,
                IsActive = req.IsActive,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await userRepository.AddAsync(user);
            await userRepository.SaveAsync();
             
            var data = user.Id; //Eklenen kullanıcının ID'si.

            return DataResult<Guid>.Success(data,$"Kullanıcı başarıyla eklendi! ID = {user.Id}.");
        }

        public async Task<DataResult<UserUpdateResponseDTO>> Update(UserUpdateDTO user , GetUserByIdRequest req)
        {
            var existingUser = await userRepository.GetByIdAsync(req.userId);

            if (existingUser == null)
            {
                return DataResult<UserUpdateResponseDTO>.Failure("Düzenlenecek kullanıcı bulunamadı!");
            }

            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.IsActive = user.IsActive;

            await userRepository.Update(existingUser);
            await userRepository.SaveAsync();

            var data = new UserUpdateResponseDTO 
            { 
                Id = existingUser.Id , 
                Email = existingUser.Email , 
                FullName = existingUser.FullName , 
                IsActive = existingUser.IsActive
            };

            return DataResult<UserUpdateResponseDTO>.Success(data, "Kullanıcı başarıyla güncellendi!");
        }

        public async Task<DataResult<Guid>> Delete(GetUserByIdRequest req)
        {
            var existingUser = await userRepository.GetByIdAsync(req.userId);
            if (existingUser == null)
            {
                return DataResult<Guid>.Failure("Belirtilen ID'ye sahip kullanıcı bulunamadı!");
            }

            existingUser.IsActive = false;
            existingUser.FullName = "Silinmiş kullanıcı";
            existingUser.Email = $"deleted_{existingUser.Id}@deleted.local";
            existingUser.PasswordHash = Guid.NewGuid().ToString();

            await userRepository.SaveAsync();

            var data = req.userId; //Silinen kullanıcının ID'si.

            return DataResult<Guid>.Success(data, "Kullanıcı hesabı silindi ve anonimleştirildi!"); 
        }

        public async Task<DataResult<Guid>> MakePassive(GetUserByIdRequest req)
        {
            var existingUser = await userRepository.GetByIdAsync(req.userId);

            if(existingUser == null) { return DataResult<Guid>.Failure("Belirtilen ID değerine sahip kullanıcı bulunamadı!"); }

            existingUser.IsActive = false;

            await userRepository.SaveAsync();

            var data = req.userId;

            return DataResult<Guid>.Success(data, $"{req.userId} ID numarasına sahip kullanıcı pasif durumuna alındı!");
        }
    }

}
            
    

