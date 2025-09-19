using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;

public interface IGetAllPMInsertedInSellFactorReturnService
{
    Task<ResultDto<List<ResultGetAllPMInsertedInSellFactorReturnDto>>> GetAllPMInsertedInSellFactorReturn(RequestGetAllPMInsertedInSellFactorReturnDto request);
}
