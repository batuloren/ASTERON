using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Models.WorkspaceMembers
{
    public class GetWorkspaceMembersByWorkspaceIdResponse
    {
        public Guid Id { get; set; }

        public Guid workspaceId {  get; set; }

        public Guid userId { get; set; }

        public Guid CreatedBy {  get; set; }

        public DateTimeOffset CreatedAt { get; set; }

    }
}
