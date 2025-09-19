using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.CreateCustomerPlaceInfoForIraq;

/// <summary>
/// درخواست برای ایجاد فروشگاه در عراق
/// </summary>
public class RequestCreateCustomerPlaceInfoForIraqDto
{
    /// <summary>
    /// عنوان فروشگاه
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = null!;

    /// <summary>
    /// Longitude
    /// طول جغرافیایی
    /// از قطب شمال تا جنوب
    /// </summary>
    public decimal Longitude { get; set; }

    /// <summary>
    /// Latitude
    /// عرض جغرافیایی
    /// از شرق تا غرب
    /// </summary>
    public decimal Latitude { get; set; }
}