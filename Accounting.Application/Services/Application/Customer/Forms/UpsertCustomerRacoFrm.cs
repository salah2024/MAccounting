using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;

namespace Accounting.Application.Services.Application.Customer.Forms;

/// <summary>
/// ایجاد و ویرایش مشتری
/// </summary>
public class UpsertCustomerRacoFrm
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
    public string FirstName { get; set; } = null!;

    /// <summary>
    /// نام خانوادگی
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    /// <summary>
    /// جنیست
    /// </summary>
    public bool Gender { get; set; }

    /// <summary>
    /// شماره موبایل
    /// </summary>
    [Required]
    [RegularExpression(@"07\d{9}")]
    public string PhoneNumber { get; set; } = null!;

    /// <summary>
    /// تاریخ تولد
    /// </summary>
    public DateTime? BirthDate { get; set; }
}