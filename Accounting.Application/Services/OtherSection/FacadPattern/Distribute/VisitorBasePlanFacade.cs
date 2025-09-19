using Accounting.Application.Interface.DistributeSection.VisitorBasePlan.Queries.GetAllCountry;
using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Queries.GetAllRoutesForInsertVisitorPlan;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Queries.GetAllCountry;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Queries.GetAllRoutesForInsertVisitorConstantRoute;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Distribute
{
    public class VisitorBasePlanFacade(IDataBaseContext context): IVisitorBasePlanFacade
    {
        private IDataBaseContext _context= context;

        private IGetAllCountryService _getAllCountryService;

        public IGetAllCountryService getAllCountryService
        {
            get
            {
                return _getAllCountryService = _getAllCountryService ?? new GetAllCountryService(_context);
            }
        }

        private IGetAllRoutesForInsertVisitorPlanService _getAllRoutesForInsertVisitorPlanService;
        public IGetAllRoutesForInsertVisitorPlanService getAllRoutesForInsertVisitorPlanService
        {
            get
            {
                return _getAllRoutesForInsertVisitorPlanService = _getAllRoutesForInsertVisitorPlanService ?? new GetAllRoutesForInsertVisitorConstantRouteService(_context);
            }
        }
    }
}
