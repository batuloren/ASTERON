using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Models.BoardMembers
{
    public class GetBoardMembersByBoardIdRequest
    {
        public Guid boardId { get; set; }
    }
}
