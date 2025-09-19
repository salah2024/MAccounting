namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;

public class ResultGetProductModelWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string MainBarcode { get; set; }
    public string KeyWord { get; set; }
    public int? JpProductId { get; set; }
    public decimal? ProfitRate { get; set; }
    public Guid? ProfitRateTypeId { get; set; }

    //public List<ResultGetProductModelBarCodeWithIdDto> lstProductModelBarCode { get; set; }
    public List<ResultGetProductModelUnitWithIdDto> lstProductModelUnit { get; set; }
    public ResultGetProductModelSizeWithIdDto? ProductModelSize { get; set; }
    public List<ResultGetProductModelOffCommissionWithIdDto> lstProductModelOffCommission { get; set; }

}