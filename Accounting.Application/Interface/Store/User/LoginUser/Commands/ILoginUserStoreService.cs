using Accounting.Common.Dto;
using Accounting.Application.Services.Store.User.LoginUser.Commands;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Interface.Store.User.LoginUser.Commands;

public interface ILoginUserStoreService
{
    //Task<ResultDto<ResultLoginUserStoreDto>> LoginUserStore(RequestLoginUserStoreDto model);
    Task<clsUserInfo> LoginUserStore(RequestLoginUserStoreDto model);
}