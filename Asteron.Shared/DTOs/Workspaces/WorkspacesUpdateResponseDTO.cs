using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.Workspaces
{
    public class WorkspacesUpdateResponseDTO
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public DateTimeOffset? ArchivedAt { get; set; }
    }
}
