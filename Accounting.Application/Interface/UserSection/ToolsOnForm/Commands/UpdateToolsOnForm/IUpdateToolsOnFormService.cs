using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.ToolsOnForm.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.UpdateToolsOnForm
{
    public interface IUpdateToolsOnFormService
    {
        ResultDto UpdateToolsOnForm(UpdateToolsOnFormFrm request);
    }
}
