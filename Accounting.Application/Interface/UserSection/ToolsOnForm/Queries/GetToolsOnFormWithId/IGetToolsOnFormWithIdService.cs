using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId
{
    public interface IGetToolsOnFormWithIdService
    {
        ResultDto<ResultGetToolsOnFormWithIdDto> GetToolsOnFormWithId(RequestGetToolsOnFormWithIdDto request);
    }
}
