using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.UpdateVisitorRoute;

public interface IUpdateVisitorPlaneService
{
    Task<ResultDto> ExecuteAsync(UpdateVisitorConstantRouteFrm reqFrm);
}