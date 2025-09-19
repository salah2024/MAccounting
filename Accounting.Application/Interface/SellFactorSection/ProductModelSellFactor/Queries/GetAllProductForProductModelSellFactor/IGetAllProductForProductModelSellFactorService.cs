using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductForProductModelSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductForProductModelSellFactor
{
    public interface IGetAllProductForProductModelSellFactorService
    {
        ResultDto<List<ResultGetAllProductForProductModelSellFactorDto>> GetAllProductForProductModelSellFactor(string LangId);
    }
}
