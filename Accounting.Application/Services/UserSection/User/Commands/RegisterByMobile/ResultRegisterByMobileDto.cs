using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterByMobile;

/// <summary>
/// نتیجه برای ثبت نامه با موبایل
/// </summary>
public class ResultRegisterByMobileDto
{
    /// <summary>
    /// خروجی نهایی در قالب یک رشته
    /// </summary>
    public string DataInBase64 { get; set; }

    /// <summary>
    /// توکن
    /// </summary>
    public string Token { get; set; }
}