using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;

public class GetAllProductModelInSellFactorReturnService(IDataBaseContext context) : IGetAllProductModelInSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllProductModelInSellFactorReturnDto>>> GetAllProductModelInSellFactorReturn(RequestGetAllProductModelInSellFactorReturnDto request)
    {
        var result = await _context.ProductModelStockSellFactorReturns.Include(x => x.ProductModelStockSellFactor)
            .ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product).Where(x => x.SellFactorReturnId == request.SellFactorReturnId)
            .Select(x => new ResultGetAllProductModelInSellFactorReturnDto
            {
                Id = x.ID,
                ReturnCount = x.ReturnCount,
                ProductName = x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.Name,
                ProductModelName = x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Name,
            }).ToListAsync();
        return new ResultDto<List<ResultGetAllProductModelInSellFactorReturnDto>>
        {
            Data = result,
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}
