using Microsoft.AspNetCore.Identity;

namespace Accounting.Common.Dto.Settings;

/// <summary>
/// ویوو مدل تنظیمات سایت موجود در فایل
/// AppSettings.json
/// </summary>
public class SiteSettings
{
    public ConnectionStrings ConnectionStrings { get; set; }
    public bool EnableEmailConfirmation { get; set; }
    public TimeSpan EmailConfirmationTokenProviderLifespan { get; set; }
    public PasswordOptions PasswordOptions { get; set; }
    public CookieOptions CookieOptions { get; set; }
    public LockoutOptions LockoutOptions { get; set; }
    public string[] EmailsBanList { get; set; }
    public string[] PasswordsBanList { get; set; }
}