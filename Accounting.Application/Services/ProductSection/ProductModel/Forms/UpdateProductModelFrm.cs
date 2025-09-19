using Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModel;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.ProductModel.Forms;

public class UpdateProductModelFrm
{
    public Guid ProductModelId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
    [RegularExpression("[0-9]*", ErrorMessage = "The entered barcode is invalid")]
    public string MainBarcode { get; set; }

    [Precision(18, 3)]
    public decimal? ProfitRate { get; set; }
    /// <summary>
    /// درصد یا ارز
    /// </summary>
    public Guid? ProfitRateTypeId { get; set; }

    //public List<ProductModelBarCodeForUpdateDto> lstProductModelBarCode { get; set; }
    public List<ProductModelUnitForUpdateDto> lstProductModelUnit { get; set; }
    //public ProductModelSizeForUpdateDto ProductModelSize { get; set; }
    public List<ProductModelOffCommissionForUpdateDto> lstProductModelOffCommission { get; set; }

    /// <summary>
    /// آیدی محصول در نرم افزار جهان پیوند
    /// </summary>
    public int? JpProductId { get; set; }
}