using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetAllPMStockInPMStockGift;

public class GetAllPMStockInPMStockGiftService(IDataBaseContext context) : IGetAllPMStockInPMStockGiftService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllPMStockInPMStockGiftDto>>> GetAllPMStockInPMStockGift(RequestGetAllPMStockInPMStockGiftDto request)
    {
        List<ResultGetAllPMStockInPMStockGiftDto> lstPMStockInPMStockGift = await
            _context.ProductModelStockGiftSellFactor.Include(x => x.ParentProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                                                    .Include(x => x.ParentProductModelStock).ThenInclude(x => x.ProductModelStockPropertySubProperties).ThenInclude(x => x.PropertySubProperty)
                .Where(x => x.SellFactorId == request.SellFactorId).Select(x => new ResultGetAllPMStockInPMStockGiftDto
                {
                    Id = x.ID,
                    ProductModelStockId = x.ProductModelStockId,
                    ParentProductModelStockId = x.ParentProductModelStockId,
                    ProductModelName = x.ProductModelStock.ProductModel.Product.Name + " " + x.ProductModelStock.ProductModel.Name,
                    ProductDate = x.ParentProductModelStock.ProductDate,
                    ExpireDate = x.ProductModelStock.ExpireDate,
                    lstPropertySubProperties = x.ProductModelStock.ProductModelStockPropertySubProperties.Select(PS => new PSForGetAllPMStockInPMStockGiftDto
                    {
                        PropertySubPropertyId = PS.PropertySubPropertyId,
                        PropertyId = PS.PropertySubProperty.PropertyId,
                        SubPropertyId = PS.PropertySubProperty.SubPropertyId,
                        PropertyName = PS.PropertySubProperty.Property.Name,
                        SubPropertyName = PS.PropertySubProperty.SubProperty.Name
                    }).ToList(),
                }).ToListAsync();
        return new ResultDto<List<ResultGetAllPMStockInPMStockGiftDto>>
        {
            IsSuccess = true,
            Data = lstPMStockInPMStockGift,
            ListCount = lstPMStockInPMStockGift.Count,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}