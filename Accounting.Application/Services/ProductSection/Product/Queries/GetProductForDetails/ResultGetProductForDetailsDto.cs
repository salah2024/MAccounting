namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;

public class ResultGetProductForDetailsDto
{
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public string ProductNickName { get; set; }
    public string ProductDescription { get; set; }
    public string ProductCode { get; set; }
    public List<ResultGetProductModelForProductDetailsDto> lstProductModel { get; set; }
}