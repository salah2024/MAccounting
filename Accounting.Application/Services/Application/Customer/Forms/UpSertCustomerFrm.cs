using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;

namespace Accounting.Application.Services.Application.Customer.Forms;

/// <summary>
/// ایجاد و ویرایش مشتری
/// </summary>
public class UpsertCustomerFrm
{
    /// <summary>
    /// آیدی
    /// </summary>
    public Guid? Id { get; set; }

    /// <summary>
    /// ملیت
    /// </summary>
    public Guid NationalityId { get; set; }

    /// <summary>
    /// نام
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; }

    /// <summary>
    /// نام خانوادگی
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; }

    /// <summary>
    /// جنیست
    /// </summary>
    public bool Gender { get; set; }

    /// <summary>
    /// شماره موبایل
    /// </summary>
    [Required]
    [RegularExpression(@"09\d{9}")]
    public string PhoneNumber { get; set; }

    /// <summary>
    /// تاریخ تولد
    /// </summary>
    [ValidPersianDateTimeAccuracy]
    public string? BirthDate { get; set; }

    /// <summary>
    /// کد ملی
    /// </summary>
    [ValidIranianNationalCode]
    public string? NationalCode { get; set; }
}