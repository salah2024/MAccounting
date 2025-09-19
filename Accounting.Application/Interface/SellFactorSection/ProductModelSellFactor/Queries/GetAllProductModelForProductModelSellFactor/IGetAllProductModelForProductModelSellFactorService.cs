using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelForProductModelSellFactor;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelForProductModelSellFactor
{
    public interface IGetAllProductModelForProductModelSellFactorService
    {
        ResultDto<List<ResultGetAllProductModelFinalForProductModelSellFactorDto>> GetAllProductModelForProductModelSellFactor(RequestGetAllProductModelForProductModelSellFactorDto request);
    }
}
