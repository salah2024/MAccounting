using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.DeleteCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.InsertNewCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetGenerateCodeForCostCenterInsert;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterWithId;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdParent;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Document;

public interface ICostCenterFacad
{
    IInsertNewCostCenterService InsertNewCostCenterService { get; }
    IUpdateCostCenterService UpdateCostCenterService { get; }
    IDeleteCostCenterService DeleteCostCenterService { get; }
    IGetAllCostCenterService GetAllCostCenterService { get; }
    IGetCostCenterForDetailsService GetCostCenterForDetailsService { get; }
    IGetCostCenterWithIdService GetCostCenterWithIdService { get; }
    IUpdateCostCenterParentService updateCostCenterParentService { get; }
    IGetGenerateCodeForCostCenterInsertService GetGenericCodeForInsertService { get; }
    IChangeParentOfCostCenterService ChangeParentOfCostCenterService { get; }
    IGetAllCostCenterWithCostCenterIdParentService getAllCostCenterWithCostCenterIdParentService { get; }
}