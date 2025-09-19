using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsGift;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsGift;

public class DeleteProductModelStockOffInDateDetailsGiftService: IDeleteProductModelStockOffInDateDetailsGiftService
{
    private IDataBaseContext _context;
    public DeleteProductModelStockOffInDateDetailsGiftService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteProductModelStockOffInDateDetailsGift(RequestDeleteProductModelStockOffInDateDetailsGiftDto Request)
    {
        clsProductModelOffInDateDetailsGift productModelOffInDateDetailsGift =
            _context.ProductModelOffInDateDetailsGifts.Where(x => x.ID == Request.ProductModelOffInDateDetailsGiftId).FirstOrDefault();
        if (productModelOffInDateDetailsGift != null)
        {
            productModelOffInDateDetailsGift.RemoveDateTime = DateTime.Now;
            productModelOffInDateDetailsGift.IsDeleted = true;
        }
        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = "Delete was successful"
        };
    }

}