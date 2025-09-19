using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;



public interface IGetAllCostCenterGroupSelectedForAccountingHeadService
{
    public ResultDto<List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>>
        GetAllCostCenterGroupSelectedForAccountingHead(
            RequestGetAllCostCenterGroupSelectedForAccountingHeadDto request);
}