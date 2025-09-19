using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularWithId;
using Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetCircularStepWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetCircularStepWithId;

public class GetCircularStepWithIdService(IDataBaseContext context) : IGetCircularStepWithIdService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<ResultGetCircularStepWithIdDto>> GetCircularStepWithId(RequestGetCircularStepWithIdDto Request)
    {
        var CircularStep = await _context.CircularSteps.Select(
                x => new ResultGetCircularStepWithIdDto()
                {
                    Id = x.ID,
                    SellType = x.SellType,
                    Count = x.Count,
                    UnitId = x.UnitId,
                    PrizeType = x.PrizeType,
                    Price = x.Price,
                    DiscountValue = x.DiscountValue,
                    DiscountTypeId = x.DiscountTypeId,
                    PaymentDeadLineDaysCount = x.PaymentDeadLineDaysCount,
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    IsActive = x.IsActive
                }).FirstOrDefaultAsync(x => x.Id == Request.Id);

        return new ResultDto<ResultGetCircularStepWithIdDto>
        {
            IsSuccess = true,
            Data = CircularStep,
            Message = ConstantKeys.RecordFound
        };
    }
}