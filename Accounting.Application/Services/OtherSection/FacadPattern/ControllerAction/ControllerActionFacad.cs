using Accounting.Application.Interface.ControllerAction;
using Accounting.Application.Interface.OtherSection.FacadPattern.ControllerAction;
using Accounting.Application.Services.ControllerAction;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Accounting.Application.Services.OtherSection.FacadPattern.ControllerAction;

public class ControllerActionFacad: IControllerActionFacad
{
    private IActionDescriptorCollectionProvider _actionDescriptorCollectionProvider;

    public ControllerActionFacad(IActionDescriptorCollectionProvider actionDescriptorCollectionProvider)
    {
        _actionDescriptorCollectionProvider = actionDescriptorCollectionProvider;
            
    }
    private IMvcActionsDiscoveryService _mvcActionDiscoveryService;

    public IMvcActionsDiscoveryService MvcActionDiscoveryService
    {
        get
        {
            return _mvcActionDiscoveryService = _mvcActionDiscoveryService ?? new MvcActionsDiscoveryService(_actionDescriptorCollectionProvider);
        }
    }
}