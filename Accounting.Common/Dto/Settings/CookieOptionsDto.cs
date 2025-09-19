namespace Accounting.Common.Dto.Settings;

/// <summary>
/// ویوو مدل تنظیمات مربوط به کوکی سیستم احراز هویت
/// APS.NET Core Identity
/// </summary>
public class CookieOptions
{
    public string AccessDeniedPath { get; set; }
    public string CookieName { get; set; }
    public TimeSpan ExpireTimeSpan { get; set; }
    public string LoginPath { get; set; }
    public string LogoutPath { get; set; }
    public bool SlidingExpiration { get; set; }
    public bool UseDistributedCacheTicketStore { set; get; }
    public DistributedSqlServerCacheOptions DistributedSqlServerCacheOptions { set; get; }
}