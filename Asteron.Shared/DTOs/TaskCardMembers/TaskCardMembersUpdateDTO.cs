using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.TaskCardMembers
{
    public class TaskCardMembersUpdateDTO
    {
        public Guid userId { get; set; }

        public Guid taskCardId { get; set; }

    }
}
