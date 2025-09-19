using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupWithIdService;

public interface IGetAccountGroupWithIdService
{
    ResultDto<ResultAccountGroupWithIdDto> GetAccountGroupWithId(RequestAccountGroupWithIdDto request);
}