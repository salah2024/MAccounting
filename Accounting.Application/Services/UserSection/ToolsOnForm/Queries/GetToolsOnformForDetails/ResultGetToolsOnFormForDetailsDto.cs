using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnformForDetails
{
    public class ResultGetToolsOnFormForDetailsDto
    {
        public Guid ToolsOnFormId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
