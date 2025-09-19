using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnformForDetails;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails
{
    public interface IGetToolsOnFormForDetailsService
    {
        ResultDto<ResultGetToolsOnFormForDetailsDto> GetToolsOnFormForDetails(
            RequestGetToolsOnFormForDetailsDto request);
    }
}
