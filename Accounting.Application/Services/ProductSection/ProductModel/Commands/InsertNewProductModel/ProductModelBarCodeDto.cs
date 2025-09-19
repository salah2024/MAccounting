using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel
{
    public class ProductModelBarCodeDto
    {
        public string Name { get; set; }
        [RegularExpression("[0-9]*", ErrorMessage = "The entered barcode is invalid")]
        public string BarCode { get; set; }
        public string Description { get; set; }
    }
}
