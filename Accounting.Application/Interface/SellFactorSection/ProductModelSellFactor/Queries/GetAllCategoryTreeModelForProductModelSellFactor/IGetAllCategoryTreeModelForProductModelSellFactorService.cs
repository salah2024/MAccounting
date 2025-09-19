using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryTreeModelForProductModelSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryTreeModelForProductModelSellFactor
{
    public interface IGetAllCategoryTreeModelForProductModelSellFactorService
    {
        ResultDto<List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto>>
            GetAllCategoryTreeModelForProductModelSellFactor(string LangId);
    }
}
