using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands.ConfirmStoreHouseReceipt;



public class ProductModelInStoreHouseReceiptDto
{
    public Guid Id { get; set; }
    public Guid ProductModelId { get; set; }
    //public long BuyCount { get; set; }
    public decimal ProductModelPrice { get; set; }
    public decimal MainSellPrice { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal BuyPrice { get; set; }
    public long AllCount { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public Guid StorehouseId { get; set; }
    public List<StorehouseCountDto> lstStorehouseCount { get; set; }
    public List<Guid> lstPropertySubPropertyIds { get; set; }
}
public class StorehouseCountDto
{
    public Guid ProductUnitId { get; set; }
    public long Count { get; set; }
    public long CountRelateUnitBase { get; set; }
}