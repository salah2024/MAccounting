using Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetAllCircularStep;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetAllCircularStep;

public class GetAllCircularStepService(IDataBaseContext context) : IGetAllCircularStepService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllCircularStepDto>>> GetAllCircularStep(RequestGetAllCircularStepDto Request)
    {
        var AllCircularStep = _context.CircularSteps.Include(x => x.Unit).Include(x => x.DiscountType).Where(x => x.CircularId == Request.CircularId)
                .Select(x => new ResultGetAllCircularStepDto()
                {
                    Id = x.ID,
                    SellTypeName = x.SellType == SellType.Numbers ? "Numbers" : "Price",
                    Count = x.Count,
                    UnitName = x.Unit.Name,
                    PrizeTypeName = (x.PrizeType == PrizeType.Product) ? "Product" : (x.PrizeType == PrizeType.Discount) ? "Discount" : "PaymentDeadLine",
                    Price = x.Price,
                    DiscountValue = x.DiscountValue,
                    DiscountTypeName = x.DiscountType.Name,
                    PaymentDeadLineDaysCount = x.PaymentDeadLineDaysCount,
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    IsActiveName = x.IsActive ? "Active" : "DeActive"
                }).ToList();

        return new ResultDto<List<ResultGetAllCircularStepDto>>
        {
            Data = AllCircularStep,
            IsSuccess = true,
            ListCount = AllCircularStep.Count,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}