using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;

/// <summary>
/// درخواست برای نمایش آیتم های فاکتور در صفحه حواله خروج
/// </summary>
public class RequestGetFactorItemForOutgoingRemittanceDto
{
    /// <summary>
    /// آیدی فاکتور ها
    /// </summary>
    [RequiredList]
    public List<Guid> FactorIds { get; set; }

    /// <summary>
    /// صفحه بندی
    /// </summary>
    public RequestPagination Pagination { get; set; } = new();

    /// <summary>
    /// جستجو روی عنوان محصول
    /// </summary>
    [MaxLength(200)]
    public string? ProductTitle { get; set; }
}