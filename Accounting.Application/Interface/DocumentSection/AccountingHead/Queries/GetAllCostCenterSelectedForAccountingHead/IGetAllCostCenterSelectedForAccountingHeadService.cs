using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;



public interface IGetAllCostCenterSelectedForAccountingHeadService
{
    ResultDto<List<ResultGetAllCostCenterSelectedForAccountingHeadDto>>
        GetAllCostCenterSelectedForAccountingHead(RequestGetAllCostCenterSelectedForAccountingHeadDto request);
}