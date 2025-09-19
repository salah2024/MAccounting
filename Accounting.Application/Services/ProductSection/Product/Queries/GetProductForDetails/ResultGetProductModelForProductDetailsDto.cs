namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;

public class ResultGetProductModelForProductDetailsDto
{
    public string ProductModelName { get; set; }
    public string ProductModelDescription { get; set; }
    public string ProductModelMainBarcode { get; set; }
    public List<ResultGetProductModelBarCodeForProductDetailsDto> lstProductModelBarCode { get; set; }
    public List<ResultGetProductModelUnitForProductDetailsDto> lstProductModelUnit { get; set; }
    //public ResultGetProductModelSizeForProductDetailsDto ProductModelSize { get; set; }
    public List<ResultGetProductModelOffCommissionForProductDetailsDto> lstProductModelOffCommission { get; set; }
}