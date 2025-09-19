using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.UserManager;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.ToolsOnForm
{
    [Table("tblToolsOnForm")]
    public class clsToolsOnForm:clsBaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual ICollection<clsFunctionsRelatedToTask> FunctionsRelatedToTasks { get; set; }

    }
}
