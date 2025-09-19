namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetMaxMinOrderPointForSHWithPMSHId;

public class ResultMaxMinOrderPointForSHDto
{
    public decimal? MaxValue { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? OrderPointValue { get; set; }
    public Guid UnitId { get; set; }
}
