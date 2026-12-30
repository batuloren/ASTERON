using Asteron.Business.Abstract.Auth;
using Asteron.DataAccess.Entities;
using Asteron.DataAccess.Repositories;
using Asteron.Shared.DTOs.AuthDTOs;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Concrete.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<Users> _repository;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<Users> _passwordHasher;

        public AuthService(
            
            IGenericRepository<Users> repository,
            ITokenService tokenService)
        {
            _repository = repository;
            _tokenService = tokenService;
            _passwordHasher = new PasswordHasher<Users>();
        }

        public async Task<DataResult<Guid>> RegisterAsync(RegisterRequest request)
        {
            if (request == null)
                return DataResult<Guid>.Failure("Geçersiz kayıt isteği!");

            if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return DataResult<Guid>.Failure("Tüm alanların doldurulması gerekiyor!");

            if (request.Password.Length <= 8)
                return DataResult<Guid>.Failure("Şifre en az 8 karakterli olmalıdır!");

            var email = request.Email.Trim().ToLowerInvariant();
            var existingUser = await _repository.GetWhereAsync(x => x.Email ==  email);

            if (existingUser.Any())
                return DataResult<Guid>.Failure("Bu e-posta adresi kullanılıyor!");

            var user = new Users
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                Email = request.Email,
                CreatedAt = DateTimeOffset.UtcNow,
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _repository.AddAsync(user);
            await _repository.SaveAsync();

            return DataResult<Guid>.Success(user.Id, "Kullanıcı başarıyla oluşturuldu!");
        }

        public async Task<DataResult<LoginResponse>> LoginAsync(LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return DataResult<LoginResponse>.Failure("E-posta ve şifre zorunludur!");

            var email = request.Email.Trim().ToLowerInvariant();

            var users = await _repository.GetWhereAsync(x => x.Email == email);

            var user = users.FirstOrDefault();

            if (user == null)
                return DataResult<LoginResponse>.Failure("E-posta veya şifre hatalı!");

            if (user.IsActive == false)
                return DataResult<LoginResponse>.Failure("Hesabınız kısıtlanmıştır. Detaylı bilgi için bizimle iletişime geçiniz.");

            var passwordResult = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash,request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
                return DataResult<LoginResponse>.Failure("E-posta veya şifre hatalı!");

            var token = _tokenService.GenerateToken(user.Id, user.FullName, user.Email);

            var response = new LoginResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                AccessToken = token,
            };

            return DataResult<LoginResponse>.Success(response, "Giriş başarılı!");
        }
    }
}
