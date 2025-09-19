namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.CheckForNotConfirmedFactor;

public interface ICheckForNotConfirmedFactorService
{
    /// <summary>
    /// باید تمامی فاکتور ها تایید شده باشند
    /// در داخل فاکتور های آمده اگر فاکتور تایید شده ایی وجود نداشت آنرا برگشت میدهیم
    /// </summary>
    Task<(bool IsSuccessful, string? NotConfirmedFactorId)> ExecuteAsync(IEnumerable<Guid> factorIds);
}