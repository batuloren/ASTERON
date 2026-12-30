using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.BoardTags
{
    public class BoardTagsUpdateDTO
    {
        public string Name {  get; set; }

        public Guid boardId { get; set; }
    }
}
