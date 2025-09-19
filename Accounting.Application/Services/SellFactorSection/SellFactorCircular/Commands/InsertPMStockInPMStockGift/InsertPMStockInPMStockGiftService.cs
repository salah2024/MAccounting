using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands.InsertPMStockInPMStockGift;

public class InsertPMStockInPMStockGiftService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertPMStockInPMStockGiftService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    public ResultDto<ResultInsertPMStockInPMStockGiftDto> InsertPMStockInPMStockGift(RequestInsertPMStockInPMStockGiftDto request)
    {
        clsProductModelStockGiftSellFactor productModelStockGiftSellFactor = new clsProductModelStockGiftSellFactor
        {
            SellFactorId = request.SellFactorId,
            ProductModelStockId = request.ProductModelStockId,
            ParentProductModelStockId = request.ParentProductModelStockId,
            Count = request.Count,
            CreatorId = _userId,
            InsertDateTime = _now
        };
        _context.ProductModelStockGiftSellFactor.Add(productModelStockGiftSellFactor);
        _context.SaveChanges();

        return new ResultDto<ResultInsertPMStockInPMStockGiftDto>
        {
            IsSuccess = true,
            Data = new ResultInsertPMStockInPMStockGiftDto
            {
                ProductModelStockGiftSellFactorId = productModelStockGiftSellFactor.ID
            },
            ListCount = 0,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}