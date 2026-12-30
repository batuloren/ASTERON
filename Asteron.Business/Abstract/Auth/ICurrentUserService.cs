using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Business.Abstract.Auth
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
    }
}
