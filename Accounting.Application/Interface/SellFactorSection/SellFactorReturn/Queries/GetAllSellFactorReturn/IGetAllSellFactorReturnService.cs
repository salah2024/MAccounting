using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;

public interface IGetAllSellFactorReturnService
{
    ResultDto<List<ResultGetAllSellFactorReturnDto>> GetAllSellFactorReturn(RequestGetAllSellFactorReturnDto Request);
}
