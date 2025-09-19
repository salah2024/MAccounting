using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.CheckPMPrizeInPMStock;

public class CheckPMPrizeInPMStockService(IDataBaseContext context) : ICheckPMPrizeInPMStockService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultCheckPMPrizeInPMStock>>> CheckPMPrizeInPMStock(RequestCheckPMPrizeInPMStock Request)
    {
        List<Guid> lstProductModelId = new List<Guid>();
        lstProductModelId.Add(Request.ProductModelId);

        //محاسبه تعداد تا سطح اول واحد محصول
        RequestForGetCountRelateUnitBase CountR = new RequestForGetCountRelateUnitBase
        {
            Count = Request.Count,
            ProductUnitId = Request.UnitId
        };
        List<RequestForGetCountRelateUnitBase> lstCountAndProductUnit = new List<RequestForGetCountRelateUnitBase>();
        lstCountAndProductUnit.Add(CountR);
        long lngAllCount = CountRelateUnitBaseService.Execute(_context, lstProductModelId, lstCountAndProductUnit);

        List<ResultCheckPMPrizeInPMStock> lstPMStock =
            await _context.ProductModelStocks.Include(x => x.ProductModel).ThenInclude(x => x.Product).Include(x => x.ProductModelStockPropertySubProperties)
            .Where(x => x.ProductModelId == Request.ProductModelId).Select(x => new ResultCheckPMPrizeInPMStock
            {
                CountInStock = x.StockCount,
                Id = x.ID,
                ProductModelId = x.ProductModelId,
                ProductModelName = x.ProductModel.Product.Name + " " + x.ProductModel.Name,
                ProductDate = x.ProductDate,
                ExpireDate = x.ExpireDate,
                lstPropertySubProperties = x.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList()
            }).ToListAsync();

        bool blnCheck = false;
        if (lstPMStock != null)
        {
            List<ResultCheckPMPrizeInPMStock> lstlstPMStockNew = new List<ResultCheckPMPrizeInPMStock>();
            foreach (var item in lstPMStock)
            {
                blnCheck = CheckPropertySubProperty.CheckProductModelPropertySubproperty(item.lstPropertySubProperties, Request.lstPropertySubPropertyIds);
                if (blnCheck)
                {
                    if (item.CountInStock > lngAllCount)
                    {
                        lstlstPMStockNew.Add(item);
                    }
                }
            }
            if (lstPMStock != null)
            {
                if (lstPMStock.Count != 0)
                {
                    return new ResultDto<List<ResultCheckPMPrizeInPMStock>>
                    {
                        IsSuccess = true,
                        Data = lstPMStock,
                        ListCount = lstPMStock.Count,
                        Message = ConstantKeys.ListMessageCorrectly
                    };
                }
            }
        }

        return new ResultDto<List<ResultCheckPMPrizeInPMStock>>
        {
            IsSuccess = false,
            Data = null,
            ListCount = 0,
            Message = ConstantKeys.ProductPrizeDoesNotExist //این محصول برای جایزه موجود نیست یا تعداد آن در انبار کمتر از مقدار درخواست‌شده است
        };
    }
}