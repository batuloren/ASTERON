using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Entities
{
    public class WorkspaceMember
    {
        public Guid Id { get; set; }

        public Guid userId { get; set; }

        public Guid workspaceId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

    }
}
