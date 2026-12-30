using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.Boards
{
    public class BoardCreateResponseDTO
    {
        public Guid Id { get; set; }

        public Guid workspaceId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Position { get; set; }

        public Guid CreatedBy { get; set; } //userId, oluşturan kullanıcının ID bilgisi burada saklanır.

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? ArchivedAt { get; set; }
    }
}
