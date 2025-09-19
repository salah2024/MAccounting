using Accounting.Application.Services.UserSection.User.Commands.RegisterByMobile;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.RegisterByMobile;

public interface IRegisterByMobileService
{
    /// <summary>
    /// سرویس ثبت نام با موبایل
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultRegisterByMobileDto>> ExecuteAsync(RequestRegisterByMobileDto request);
}