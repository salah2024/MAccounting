using Accounting.Common.Attributes;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;

/// <summary>
/// درخواست ویرایش تارگت ویزیتور
/// </summary>
public class UpdateVisitorTargetFrm
{
    public Guid VisitorTargetId { get; set; }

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