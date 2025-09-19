using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands;

public class DeletePMStockInPMStockGiftService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeletePMStockInPMStockGiftService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public async Task<ResultDto> DeletePMStockInPMStockGift(RequestDeletePMStockInPMStockGiftDto request)
    {
        clsProductModelStockGiftSellFactor PMGift = await _context.ProductModelStockGiftSellFactor.FirstOrDefaultAsync(x => x.ID == request.PMStockInPMStockGiftId);
        if (PMGift != null)
        {
            PMGift.IsDeleted = true;
            PMGift.DeleterId = _userId;
            PMGift.RemoveDateTime = _now;
        }
        _context.SaveChangesAsync();

        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.DeleteDoneSuccessfully
        };
    }
}