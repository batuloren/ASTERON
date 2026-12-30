using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.TaskCards
{
    public class TaskCardCreateDTO
    {
        public Guid listId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Priority { get; set; }

        public DateTimeOffset? DueDate { get; set; }

        public int Position { get; set; }

        public Guid CreatedBy { get; set; } // Task'ı oluşturan kişinin bilgisi.

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? DoneAt { get; set; }
    }
}
