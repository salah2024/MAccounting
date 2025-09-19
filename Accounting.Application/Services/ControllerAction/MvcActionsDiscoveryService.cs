using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Reflection;
using Accounting.Application.Interface.ControllerAction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Accounting.Application.Services.ControllerAction;

public class MvcActionsDiscoveryService: IMvcActionsDiscoveryService
{

    public MvcActionsDiscoveryService(IActionDescriptorCollectionProvider actionDescriptorCollectionProvider)
    {
        var actionDescriptors = actionDescriptorCollectionProvider.ActionDescriptors.Items;
        foreach (var actionDescriptor in actionDescriptors)
        {
            var descriptor = actionDescriptor as ControllerActionDescriptor;
            if (descriptor == null)
            {
                continue;
            }

            var controllerTypeInfo = descriptor.ControllerTypeInfo;
            var actionMethodInfo = descriptor.MethodInfo;
            var actionMethodAttributes = actionMethodInfo.GetCustomAttributes(true);
            MvcActions.Add(new MvcActionDto
            {
                ControllerName = descriptor.ControllerName,
                ActionName = descriptor.ActionName,
                AreaName = controllerTypeInfo.GetCustomAttribute<AreaAttribute>()?.RouteValue,
                DisplayName = GetDisplayName(actionMethodAttributes)
            });
        }

            
    }

    private static string GetDisplayName(object[] attributes) =>
        attributes.OfType<DisplayNameAttribute>().FirstOrDefault()?.DisplayName ??
        attributes.OfType<DisplayAttribute>().FirstOrDefault()?.Name ?? string.Empty;


    public ICollection<MvcActionDto> MvcActions { get; } = new HashSet<MvcActionDto>();
}