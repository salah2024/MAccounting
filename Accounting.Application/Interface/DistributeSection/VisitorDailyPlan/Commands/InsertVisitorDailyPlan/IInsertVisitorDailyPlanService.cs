using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;
using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;

public interface IInsertVisitorDailyPlanService
{
    /// <summary>
    /// ایجاد برنامه روزانه ویزیتور
    /// </summary>
    /// <param name="reqFrm"></param>
    /// <returns></returns>
    Task<ResultDto<ResultInsertVisitorDailyPlanDto>> ExecuteAsync(CreateVisitorDailyPlanFrm reqFrm);
}