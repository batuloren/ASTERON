using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.WorkspaceTags
{
    public class WorkspaceTagsCreateResponseDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid workspaceId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
