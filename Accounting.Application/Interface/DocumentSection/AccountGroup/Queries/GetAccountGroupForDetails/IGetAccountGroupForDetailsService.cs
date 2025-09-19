using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;

public interface IGetAccountGroupForDetailsService
{
    ResultDto<ResultAccountGroupForDetailsDto> GetAccountGroupForDetails(RequestAccountGroupForDetailsDto request);
}