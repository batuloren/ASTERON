using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.Lists
{
    public class ListCreateDTO
    {       
        public Guid boardId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Position { get; set; }

        public Guid CreatedBy { get; set; } // Oluşturan Board sahibi veya paylaşılan Board üzerinde bu listeyi oluşturan diğer kullanıcının tutulduğu alan.

        public DateTimeOffset CreatedAt { get; set; }

    }
}
