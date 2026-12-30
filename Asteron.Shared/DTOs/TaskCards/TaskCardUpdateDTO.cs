using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.TaskCards
{
    public class TaskCardUpdateDTO
    {
        public Guid Id { get; set; }

        public Guid listId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public DateTimeOffset? DueDate { get; set; }

        public int Position { get; set; }

        public DateTimeOffset? DoneAt { get; set; }

        public Guid ArchivedBy { get; set; } //Arşivleyen kişinin bilgisi tutulur.

        public DateTimeOffset? ArchivedAt { get; set; }
    }
}
