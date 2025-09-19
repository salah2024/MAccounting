using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForUpdate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupForUpdate
{
    public interface IGetAccountGroupForUpdateService
    {
        ResultDto<ResultAccountGroupForUpdateDto> GetAccountGroupForUpdate(RequestAccountGroupForUpdateDto request);
    }
}
