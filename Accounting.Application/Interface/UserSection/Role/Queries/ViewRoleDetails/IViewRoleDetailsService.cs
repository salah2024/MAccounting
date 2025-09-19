using Accounting.Application.Services.UserSection.Role.Queries.ViewRoleDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Role.Queries.ViewRoleDetails;

public interface IViewRoleDetailsService
{
    public ResultDto<ResultRoleForDetailsDto> ViewRoleDetails(RequestRoleForDetailsDto Request, ResultGetTokenDto resultGetTokenDto);
}