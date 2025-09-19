using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetAllToolsOnForm;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnForm
{
    public interface IGetAllToolsOnFormService
    {
        ResultDto<List<ResultAllToolsOnFormDto>> GetAllToolsOnForm(RequestAllToolsOnFormDto request);
    }
}
