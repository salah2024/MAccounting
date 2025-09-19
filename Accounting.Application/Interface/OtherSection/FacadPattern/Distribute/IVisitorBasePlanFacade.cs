using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.DistributeSection.VisitorBasePlan.Queries.GetAllCountry;
using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Queries.GetAllRoutesForInsertVisitorPlan;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Distribute
{
    public interface IVisitorBasePlanFacade
    {
        IGetAllCountryService getAllCountryService { get; }
        IGetAllRoutesForInsertVisitorPlanService getAllRoutesForInsertVisitorPlanService { get; }
    }
}
