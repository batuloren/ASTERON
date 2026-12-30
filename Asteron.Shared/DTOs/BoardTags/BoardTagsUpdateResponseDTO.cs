using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.BoardTags
{
    public class BoardTagsUpdateResponseDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public Guid boardId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt {  get; set; }

    }
}
