using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Models.BoardTags
{
    public class GetBoardTagsByNameResponse
    {
        public Guid Id {  get; set; }

        public Guid boardId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
