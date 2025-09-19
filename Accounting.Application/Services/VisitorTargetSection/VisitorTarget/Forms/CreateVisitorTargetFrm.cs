using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;

/// <summary>
/// درخواست ایجاد تارگت ویزیتور
/// </summary>
public class CreateVisitorTargetFrm
{
    /// <summary>
    /// آیدی ویزیتور
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// برای ماه چندم تارگت اضافه شود
    /// </summary>
    [Range(1, 12)]
    public byte Month { get; set; }

    private HashSet<VisitorTargetProductDto> _products = new(new VisitorTargetProductDtoComparer());

    /// <summary>
    /// محصولاتی که به عنوان تارگت انتخاب میشوند
    /// </summary>
    [RequiredList]
    public List<VisitorTargetProductDto> Products
    {
        get => _products.ToList();
        set => _products = new HashSet<VisitorTargetProductDto>(value, new VisitorTargetProductDtoComparer());
    }
}