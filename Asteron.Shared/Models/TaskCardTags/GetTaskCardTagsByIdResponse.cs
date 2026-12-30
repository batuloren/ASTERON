using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Models.TaskCardTags
{
    public class GetTaskCardTagsByIdResponse
    {
        public Guid taskCardId {  get; set; }

        public string Name { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
