using Accounting.Application.Interface.ControllerAction;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.ControllerAction;

public interface IControllerActionFacad
{
    IMvcActionsDiscoveryService MvcActionDiscoveryService { get; }
}