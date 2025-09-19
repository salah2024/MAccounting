using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetNotPrintedInvoiceDrafts;

/// <summary>
/// خروجی گرفتن پیش فاکتور ها
/// </summary>
public class ResultGetNotPrintedInvoiceDraftsDto
{
    /// <summary>
    /// آیدی پیش فاکتور
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// شماره فاکتور
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// تاریخ نهایی شدن پیش فاکتور توسط مشتری
    /// </summary>
    public string ConfirmDateTime { get; set; } = null!;

    /// <summary>
    /// نام کامل مشتری
    /// </summary>
    public string CustomerFullName { get; set; } = null!;

    /// <summary>
    /// شماره مشتری
    /// </summary>
    public string PhoneNumber { get; set; } = null!;
}