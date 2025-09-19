using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;

public class DeleteProductModelStockOffInDateService: IDeleteProductModelStockOffInDateService
{
    private IDataBaseContext _context;
    public DeleteProductModelStockOffInDateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteProductModelStockOffInDate(RequestDeleteProductModelStockOffInDateDto Request)
    {
        clsProductModelOffInDate productModelOffInDate =
            _context.ProductModelOffInDates.Where(x => x.ID == Request.ProductModelOffInDateId).FirstOrDefault();
        if (productModelOffInDate!=null)
        {
            productModelOffInDate.RemoveDateTime = DateTime.Now;
            productModelOffInDate.IsDeleted = true;
        }
        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = "Delete was successful"
        };
    }
}