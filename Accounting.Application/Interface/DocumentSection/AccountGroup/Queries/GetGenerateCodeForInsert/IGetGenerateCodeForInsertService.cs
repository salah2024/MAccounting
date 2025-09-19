using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Document.AccountGroup.Queries.GetGenerateCodeForInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Document.AccountGroup.Queries.GetGenerateCodeForInsert
{
    public interface IGetGenerateCodeForInsertService
    {
        ResultDto<ResultGetGenerateCodeDto> GetGenerateCodeForInsert();
    }
}
