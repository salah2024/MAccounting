using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetAllToolsOnForm
{
    public class RequestAllToolsOnFormDto
    {
        
        public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
