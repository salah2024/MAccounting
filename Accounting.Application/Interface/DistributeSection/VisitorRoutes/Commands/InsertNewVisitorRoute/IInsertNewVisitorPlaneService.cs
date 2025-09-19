using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Commands.InsertNewVisitorConstantRoute;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.InsertNewVisitorRoute;

public interface IInsertNewVisitorPlaneService
{
    Task<ResultDto<ResultInsertNewVisitorPlanDto>> ExecuteAsync(CreateVisitorBasePlanFrm reqFrm);
}