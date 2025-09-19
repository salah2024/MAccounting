using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Commands.VerifyCodeInRegistration;

/// <summary>
/// درخواست تایید کردن کد هنگام ثبت نام
/// </summary>
public class RequestVerifyCodeInRegistrationDto
{
    /// <summary>
    /// توکن
    /// </summary>
    [Required]
    public string Token { get; set; }

    [Required]
    [RegularExpression(@"09\d{9}")]
    public string Mobile { get; set; }

    /// <summary>
    /// کد تایید کاربر
    /// </summary>
    [Required]
    [MaxLength(6)]
    public string ActivationCode { get; set; }
}