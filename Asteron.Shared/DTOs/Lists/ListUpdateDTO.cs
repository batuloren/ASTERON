using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.Lists
{
    public class ListUpdateDTO
    {
        public Guid boardId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Position { get; set; }

        public Guid? ArchivedBy { get; set; } //Arşivleyen kişinin bilgisi tutulur.

        public Guid? DeletedBy { get; set; }

        public DateTime DeletedAt { get; set; }

        public DateTimeOffset? ArchivedAt { get; set; }

    }
}
