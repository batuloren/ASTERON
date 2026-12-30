using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.WorkspaceTags
{
    public class WorkspaceTagsUpdateDTO
    {
        public string Name { get; set; }

        public Guid workspaceId { get; set; }

    }
}
