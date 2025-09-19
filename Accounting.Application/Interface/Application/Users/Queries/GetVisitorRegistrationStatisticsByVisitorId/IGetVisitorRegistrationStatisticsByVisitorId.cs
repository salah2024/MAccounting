using Accounting.Application.Services.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;

namespace Accounting.Application.Interface.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;

public interface IGetVisitorRegistrationStatisticsByVisitorId
{
    /// <summary>
    /// گرفتن آمار ثبت نام ویزیتور
    /// </summary>
    /// <returns></returns>
    Task<List<int>> ExecuteAsync(byte previousDaysCount, Guid visitorId);
}