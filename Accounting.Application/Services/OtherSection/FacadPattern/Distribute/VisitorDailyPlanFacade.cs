using Accounting.Application.Interface.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Distribute;

public class VisitorDailyPlanFacade : IVisitorDailyPlanFacade
{
    private readonly IDataBaseContext _context;

    public VisitorDailyPlanFacade(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertVisitorDailyPlanService? _insertVisitorDailyPlanService;
    public IInsertVisitorDailyPlanService InsertVisitorDailyPlanService
    {
        get
        {
            return _insertVisitorDailyPlanService ??= new InsertVisitorDailyPlanService(_context);
        }
    }
}