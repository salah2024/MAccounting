using Accounting.Application.Interface.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;

public class InsertVisitorDailyPlanService : IInsertVisitorDailyPlanService
{
    private readonly IDataBaseContext _context;

    public InsertVisitorDailyPlanService(IDataBaseContext context)
    {
        _context = context;
    }

    public async Task<ResultDto<ResultInsertVisitorDailyPlanDto>> ExecuteAsync(CreateVisitorDailyPlanFrm reqFrm)
    {
        var result = new ResultDto<ResultInsertVisitorDailyPlanDto>();

        // بررسی صحت ویزیتور
        if (!await _context.Users.Where(x => x.UserInRoles.Any(uin => uin.RoleId == ConstantKeys.VisitorRoleId))
                .Where(x => x.IsActive)
                .AnyAsync(x => x.Id == reqFrm.VisitorId))
        {
            result.Message = "Visitor was not found!";
            return result;
        }

        // تاریخ ویزیت باید در بازه زمانی سال مالی جاری باشد
        if (false)
        {
            result.Message = "Date time is out of the current financial year date time";
            return result;
        }

        result.IsSuccess = true;
        await _context.SaveChangesAsync();
        return result;
    }
}