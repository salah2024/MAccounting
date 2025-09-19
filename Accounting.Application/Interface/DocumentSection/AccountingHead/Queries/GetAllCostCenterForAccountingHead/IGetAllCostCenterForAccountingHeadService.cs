using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;

public interface IGetAllCostCenterForAccountingHeadService
{
    ResultDto<List<ResultGetAllCostCenterForAccountingHeadDto>> GetAllCostCenterForAccountingHead();
}