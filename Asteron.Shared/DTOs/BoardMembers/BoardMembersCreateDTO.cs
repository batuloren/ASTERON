using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.BoardMembers
{
    public class BoardMembersCreateDTO
    {
        public Guid userId { get; set; }

        public Guid boardId {  get; set; }

        public Guid CreatedBy {  get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
