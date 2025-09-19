namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetAllPMStockInPMStockGift;

public class ResultGetAllPMStockInPMStockGiftDto
{
    public Guid Id { get; set; }
    public string ProductModelName { get; set; }
    public Guid ProductModelStockId { get; set; }
    public Guid? ParentProductModelStockId { get; set; }
    public long Count { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public List<PSForGetAllPMStockInPMStockGiftDto> lstPropertySubProperties { get; set; }
}
