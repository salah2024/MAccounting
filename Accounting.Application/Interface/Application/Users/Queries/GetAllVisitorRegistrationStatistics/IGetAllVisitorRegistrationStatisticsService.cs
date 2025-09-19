using Accounting.Application.Services.Application.Users.Queries.GetAllVisitorRegistrationStatistics;

namespace Accounting.Application.Interface.Application.Users.Queries.GetAllVisitorRegistrationStatistics;

public interface IGetAllVisitorRegistrationStatisticsService
{
    /// <summary>
    /// گرفتن آمار تعداد ثبت نام تمامی ویزیتور ها
    /// </summary>
    /// <returns></returns>
    Task<ResultGetAllVisitorRegistrationStatisticsDto> ExecuteAsync(RequestGetAllVisitorRegistrationStatisticsDto request);
}