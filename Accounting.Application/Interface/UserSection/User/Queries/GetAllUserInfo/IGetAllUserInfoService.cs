using Accounting.Application.Services.UserSection.User.Queries.GetAllUserInfo;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetAllUserInfo;

public interface IGetAllUserInfoService
{
    List<ResultGetAllUserInfoDto> GetAllUserInfo();
}