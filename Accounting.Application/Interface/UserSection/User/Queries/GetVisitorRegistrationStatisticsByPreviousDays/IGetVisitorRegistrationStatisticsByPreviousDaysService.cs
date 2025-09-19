namespace Accounting.Application.Interface.UserSection.User.Queries.GetVisitorRegistrationStatisticsByPreviousDays;

public interface IGetVisitorRegistrationStatisticsByPreviousDaysService
{
    /// <summary>
    /// گرفتن آمار ثبت نام روزانه ویزیتور
    /// </summary>
    /// <returns></returns>
    Task<List<int>> ExecuteAsync(byte previousDaysCount);
}
