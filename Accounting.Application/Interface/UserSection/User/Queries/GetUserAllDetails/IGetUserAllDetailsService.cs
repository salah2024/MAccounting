using Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserAllDetails;

public interface IGetUserAllDetailsService
{
    public ResultDto<ResultUserAllDetailsDto> GetUserAllDetails(RequestGetUserAllDetailsDto Request);
}