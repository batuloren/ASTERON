using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Models.TaskCardMembers
{
    public class GetTaskCardMembersByTaskCardIdResponse
    {
        public Guid taskCardId {  get; set; }

        public Guid userId {  get; set; }

        public Guid CreatedBy {  get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
