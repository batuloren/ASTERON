using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.DTOs.TaskCardAttachments
{
    public class TaskCardAttachmentsUpdateResponseDTO
    {
        public Guid Id { get; set; }

        public Guid taskCardId { get; set; }

        public string fileName { get; set; }

        public string fullPath { get; set; }
    }
}
