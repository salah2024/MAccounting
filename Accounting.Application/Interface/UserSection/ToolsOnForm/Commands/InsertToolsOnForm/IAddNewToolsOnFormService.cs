using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.ToolsOnForm.Commands.InsertToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.InsertToolsOnForm
{
    public interface IAddNewToolsOnFormService
    {
        ResultDto<ResultAddNewToolsOnFormDto> AddNewToolsOnForm(NewToolsOnFormFrm request);
    }
}
