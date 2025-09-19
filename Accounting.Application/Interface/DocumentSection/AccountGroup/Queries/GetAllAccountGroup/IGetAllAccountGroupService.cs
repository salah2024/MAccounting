using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllAccountGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Queries;

public interface IGetAllAccountGroupService
{
    ResultDto<List<ResultGetAllAccountGroupDto>> GetAllAccountGroup(RequestGetAllAccountGroupDto request);
}