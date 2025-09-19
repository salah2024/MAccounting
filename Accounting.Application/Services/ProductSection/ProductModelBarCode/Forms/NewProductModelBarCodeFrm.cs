using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.ProductModelBarCode.Forms;

public class NewProductModelBarCodeFrm
{
    public Guid ProductModelId { get; set; }
    public string Name { get; set; }
    [RegularExpression("^[A-Z0-9 $%+-./]+$", ErrorMessage = "The entered barcode is invalid")]
    public string BarCode { get; set; }
    public string Description { get; set; }
}