using Accounting.Application.Services.UserSection.User.Queries.CheckForDuplicateMobile;

namespace Accounting.Application.Interface.UserSection.User.Queries.CheckForDuplicateMobile;

public interface ICheckForDuplicateMobileService
{
    /// <summary>
    /// بررسی تکراری بودن شماره موبایل
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<bool> ExecuteAsync(RequestCheckForDuplicateMobileDto request);
}