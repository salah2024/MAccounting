using Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.ProductModel.Forms;

public class NewProductModelFrm
{
    public Guid ProductId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }


    [RegularExpression("[0-9]*", ErrorMessage = "The entered barcode is invalid")]
    public string MainBarcode { get; set; }
    public string KeyWord { get; set; }


    [Precision(18, 3)]
    public decimal? ProfitRate { get; set; }


    /// <summary>
    /// درصد یا ارز
    /// </summary>
    public Guid? ProfitRateTypeId { get; set; }


    //public List<ProductModelBarCodeDto> lstProductModelBarCode { get; set; }
    public List<ProductModelUnitDto> lstProductModelUnit { get; set; }
    //public ProductModelSizeDto ProductModelSize { get; set; }
    public List<ProductModelOffCommissionDto> lstProductModelOffCommission { get; set; }

    /// <summary>
    /// آیدی محصول در نرم افزار جهان پیوند
    /// </summary>
    public int? JpProductId { get; set; }
}