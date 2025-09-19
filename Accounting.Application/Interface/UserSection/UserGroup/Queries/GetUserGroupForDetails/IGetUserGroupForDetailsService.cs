using Accounting.Application.Services.UserSection.UserGroup.Queries.GetUserGroupForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroup.Queries.GetUserGroupForDetails;

public interface IGetUserGroupForDetailsService
{
    ResultDto<ResultUserGroupForDetailsDto> GetUserGroupForDetails(RequestUserGroupForDetailsDto Request);
}