namespace Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;

public class ProductModelSellFactorDto
{
    public Guid ProductModelStockId { get; set; }
    public long SellCount { get; set; }
    public decimal ProductModelPrice { get; set; }
    //public DateTime? ProductDate { get; set; }
    //public DateTime? ExpireDate { get; set; }
    //public Guid StorehouseId { get; set; }
    //public List<Guid> lstPropertySubPropertyIds { get; set; }
}