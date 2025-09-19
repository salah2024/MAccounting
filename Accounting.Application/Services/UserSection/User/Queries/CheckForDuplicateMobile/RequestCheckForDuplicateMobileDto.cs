using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.User.Queries.CheckForDuplicateMobile;

/// <summary>
/// درخواست برای بررسی تکراری بودن شماره موبایل
/// </summary>
public class RequestCheckForDuplicateMobileDto
{
    /// <summary>
    /// شماره موبایل
    /// </summary>
    [RegularExpression(@"09\d{9}")]
    public string Mobile { get; set; }

    /// <summary>
    /// آیدی کاربر
    /// </summary>
    public Guid CustomerId { get; set; }
}
