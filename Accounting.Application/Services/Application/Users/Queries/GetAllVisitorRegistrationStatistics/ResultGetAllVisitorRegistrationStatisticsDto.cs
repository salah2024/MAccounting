using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.Users.Queries.GetAllVisitorRegistrationStatistics;

/// <summary>
/// نتیجه آمار ثبت نام کل ویزیتور ها
/// </summary>
public class ResultGetAllVisitorRegistrationStatisticsDto
{
    /// <summary>
    /// آیدی ویزیتور ها
    /// </summary>
    public List<Guid> Ids { get; set; }

    /// <summary>
    /// نام کامل ویزیتور ها
    /// </summary>
    public List<string> FullNames { get; set; }

    /// <summary>
    /// تعداد ثبت نام ویزیتور ها
    /// </summary>
    public List<int> RegistrationCount { get; set; }
}