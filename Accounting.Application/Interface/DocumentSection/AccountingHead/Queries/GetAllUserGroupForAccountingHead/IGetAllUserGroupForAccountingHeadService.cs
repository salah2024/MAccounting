using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupWithSelectedForAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllUserGroupForAccountingHead;

public interface IGetAllUserGroupForAccountingHeadService
{
    public ResultDto<List<ResultGetAllUserGroupForAccountingHeadDto>> GetAllUserGroupForAccountingHead();
}