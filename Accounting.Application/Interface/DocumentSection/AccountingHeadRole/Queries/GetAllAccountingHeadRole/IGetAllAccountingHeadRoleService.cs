using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;

public interface IGetAllAccountingHeadRoleService
{
    ResultDto<List<ResultGetAllAccountingHeadRoleDto>> GetAllAccountingHeadRole(RequestGetAllAccountingHeadRoleDto request);
}