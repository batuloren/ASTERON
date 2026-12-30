using Asteron.Shared.DTOs.AuthDTOs;
using Asteron.Shared.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Abstract.Auth
{
    public interface IAuthService
    {
        Task<DataResult<Guid>> RegisterAsync(RegisterRequest request);
        
        Task<DataResult<LoginResponse>> LoginAsync(LoginRequest request);
    
    }
}
