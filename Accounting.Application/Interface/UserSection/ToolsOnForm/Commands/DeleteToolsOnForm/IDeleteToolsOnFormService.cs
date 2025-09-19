using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm
{
    public interface IDeleteToolsOnFormService
    {
        ResultDto DeleteToolsOnForm(RequestDeleteToolsOnFormDto request);
    }
}
