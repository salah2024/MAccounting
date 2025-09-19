namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelForDetails;

public class ResultGetProductModelForDetailsDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string MainBarcode { get; set; }
    public List<ResultGetProductModelBarCodeForDetailsDto> lstProductModelBarCode { get; set; }
    public List<ResultGetProductModelUnitForDetailsDto> lstProductModelUnit { get; set; }
    public ResultGetProductModelSizeForDetailsDto ProductModelSize { get; set; }
    public List<ResultGetProductModelOffCommissionForDetailsDto> lstProductModelOffCommission { get; set; }

}