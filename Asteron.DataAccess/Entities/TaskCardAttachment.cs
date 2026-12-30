using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Entities
{
    public class TaskCardAttachment
    {
      public Guid Id { get; set; }

      public Guid taskCardId { get; set; }

      public string FileName { get; set; } = string.Empty;

      public string FullPath { get; set; } = string.Empty;
    }
}
