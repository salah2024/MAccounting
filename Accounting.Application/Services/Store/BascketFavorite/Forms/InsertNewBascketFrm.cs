using Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;

namespace Accounting.Application.Services.Store.BascketFavorite.Forms;

public class InsertNewBascketFrm
{
    public Guid UserId { get; set; }
    public List<ProductModelStockForBascketDto> lstProductModelStock { get; set; }
}