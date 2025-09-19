using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;

public interface IGetAllSellFactorReturnWithSellFactorIdService
{
    Task<ResultDto<List<ResultGetAllSellFactorReturnWithSellFactorIdDto>>> GetAllSellFactorReturnWithSellFactorId(RequestGetAllSellFactorReturnWithSellFactorIdDto Request);
}
