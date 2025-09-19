namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms.InsertMaxMinOrderPointForSH;

public class InsertMaxMinOrderPointForSHFrm
{
    public Guid ProductModelStorehouseId { get; set; }
    public decimal? MaxValue { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? OrderPointValue { get; set; }
    public Guid UnitId { get; set; }
}
