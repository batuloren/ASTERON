using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Abstract.Auth
{
    public interface ITokenService
    {
        string GenerateToken(
            Guid userId,
            string fullName,
            string email
            );
    }
}
