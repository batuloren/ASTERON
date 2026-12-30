using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.Lists
{
    public class ListUpdateResponseDTO
    {
        public Guid Id { get; set; }

        public Guid boardId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Position { get; set; }

        public Guid CreatedBy { get; set; } // Oluşturan Board sahibi veya paylaşılan Board üzerinde bu listeyi oluşturan diğer kullanıcının tutulduğu alan.

        public DateTimeOffset CreatedAt { get; set; }

        public Guid? DeletedBy { get; set; } //Silen kişinin bilgisi tutulur.

        public DateTimeOffset? DeletedAt { get; set; }

        public Guid? ArchivedBy { get; set; } //Arşivleyen kişinin bilgisi tutulur.

        public DateTimeOffset? ArchivedAt { get; set; }
    }
}
