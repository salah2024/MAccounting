namespace Accounting.Application.Services.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;

public class RequestInsertProductModelOffForPMStockDto
{
    public Guid ProductModelId { get; set; }
    public Guid UnitId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<OffsForInsertProductModelOffForPMStockDto> lstOffs { get; set; }
    public List<GiftsForInsertProductModelOffForPMStockDto> lstGifts { get; set; }
}