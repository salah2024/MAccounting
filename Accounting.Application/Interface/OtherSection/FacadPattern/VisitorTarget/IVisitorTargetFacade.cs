using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.DeleteVisitorTarget;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.UpdateVisitorTarget;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.VisitorTarget;

public interface IVisitorTargetFacade
{
    ICreateVisitorTargetService CreateVisitorTargetService { get; }
    IUpdateVisitorTargetService UpdateVisitorTargetService { get; }
    IDeleteVisitorTargetService DeleteVisitorTargetService { get; }
}