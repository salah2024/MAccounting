using Accounting.Application.Services.ControllerAction;

namespace Accounting.Application.Interface.ControllerAction;

public interface IMvcActionsDiscoveryService
{
    ICollection<MvcActionDto>  MvcActions { get; }
}