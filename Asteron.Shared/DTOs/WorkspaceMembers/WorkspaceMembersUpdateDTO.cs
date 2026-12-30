using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.WorkspaceMembers
{
    public class WorkspaceMembersUpdateDTO
    {
        public Guid userId {  get; set; }

        public Guid workspaceId { get; set; }

    }
}
