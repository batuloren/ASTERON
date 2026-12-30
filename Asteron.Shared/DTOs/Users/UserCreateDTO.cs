using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.Users
{
    public class UserCreateDTO
    {
        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public DateTimeOffset CreatedAt { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
