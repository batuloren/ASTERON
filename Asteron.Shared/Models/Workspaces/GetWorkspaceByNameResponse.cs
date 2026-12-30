using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Models.Workspaces
{
    public class GetWorkspaceByNameResponse
    {
        public string Description { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? ArchivedAt { get; set; }
    }
}
