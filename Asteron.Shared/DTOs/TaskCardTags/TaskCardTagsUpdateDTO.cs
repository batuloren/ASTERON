using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.TaskCardTags
{
    public class TaskCardTagsUpdateDTO
    {
        public string Name { get; set; }

        public Guid taskCardId { get; set; }

    }
}
