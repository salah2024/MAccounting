using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;



public interface IGetAllCostCenterGroupForAccountingHeadService
{
    ResultDto<List<ResultGetAllCostCenterGroupForAccountingHeadDto>>
        GetAllCostCenterGroupForAccountingHead(RequestGetAllCostCenterGroupForAccountingHeadDto request);
}