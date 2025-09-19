using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllNatureAccountGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAllNatureAccountGroup;

public interface IGetAllNatureAccountGroupService
{
    ResultDto<List<ResultAllNatureForAccountGroupDto>> GetAllNatureAccountGroup();
}