using Accounting.Application.Interface.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;

public interface IVisitorDailyPlanFacade
{
    IInsertVisitorDailyPlanService InsertVisitorDailyPlanService { get; }
}