using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.InsertNewVisitorRoute;
using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.UpdateVisitorRoute;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;

public interface IVisitorPlanFacad
{
    IInsertNewVisitorPlaneService InsertNewVisitorPlanService { get; }
    IUpdateVisitorPlaneService UpdateVisitorPlaneService { get; }
}