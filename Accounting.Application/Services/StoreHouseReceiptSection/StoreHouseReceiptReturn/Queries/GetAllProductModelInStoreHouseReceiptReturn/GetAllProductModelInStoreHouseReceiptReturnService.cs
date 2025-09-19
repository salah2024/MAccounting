using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;

public class GetAllProductModelInStoreHouseReceiptReturnService(IDataBaseContext context): IGetAllProductModelInStoreHouseReceiptReturnService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllProductModelInStoreHouseReceiptReturnDto>>>
        GetAllProductModelInStoreHouseReceiptReturn(RequestGetAllProductModelInStoreHouseReceiptReturnDto request)
    {
        var result = await _context.ProductModelStoreHouseReceiptReturns.Include(x => x.ProductModelStoreHouseReceipt)
            .ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product).Where(x => x.StoreHouseReceiptReturnId == request.StoreHouseReceiptReturnId)
            .Select(x => new ResultGetAllProductModelInStoreHouseReceiptReturnDto
            {
                Id = x.ID,
                ReturnCount = x.ReturnCount,
                ProductName = x.ProductModelStoreHouseReceipt.ProductModel.Product.Name,
                ProductModelName = x.ProductModelStoreHouseReceipt.ProductModel.Name,
            }).ToListAsync();

        return new ResultDto<List<ResultGetAllProductModelInStoreHouseReceiptReturnDto>>
        {
            Data = result,
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}
