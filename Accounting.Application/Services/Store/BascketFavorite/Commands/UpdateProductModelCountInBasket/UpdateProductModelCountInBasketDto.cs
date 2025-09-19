namespace Accounting.Application.Services.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;

public class UpdateProductModelCountInBasketDto
{
    public Guid ProductModelStockID { get; set; }
    /// <summary>
    /// 1-increase
    /// 2-decrease
    /// 5-updateCount
    /// </summary>
    public int Type { get; set; }
    public int lngCount { get; set; }
    public string UnitCount { get; set; }
}
