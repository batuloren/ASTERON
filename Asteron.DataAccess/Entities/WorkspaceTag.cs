using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Entities
{
    public class WorkspaceTag
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public Guid workspaceId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

    }
}
