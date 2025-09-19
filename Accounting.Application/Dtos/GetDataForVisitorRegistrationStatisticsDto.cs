using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Dtos;

/// <summary>
/// خروجی برای آمار ثبت نام یک ویزیتور
/// </summary>
public class GetDataForVisitorRegistrationStatisticsDto
{
    /// <summary>
    /// نام کامل ویزیتور
    /// </summary>
    public string VisitorFullName { get; set; }

    /// <summary>
    /// عنوان روز های قبل
    /// </summary>
    public List<string> PreviousDayNames { get; set; }

    /// <summary>
    /// تعداد ثبت نام
    /// </summary>
    public List<int> RegistrationCount { get; set; }
}
