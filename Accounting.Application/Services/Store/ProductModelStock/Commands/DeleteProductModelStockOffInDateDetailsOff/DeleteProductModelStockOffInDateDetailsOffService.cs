using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsOff;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDateDetailsOff;

public class DeleteProductModelStockOffInDateDetailsOffService : IDeleteProductModelStockOffInDateDetailsOffService
{
    private IDataBaseContext _context;
    public DeleteProductModelStockOffInDateDetailsOffService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteProductModelStockOffInDateDetailsOff(RequestDeleteProductModelStockOffInDateDetailsOffDto Request)
    {
        clsProductModelOffInDateDetailsOff productModelOffInDateDetailsOff =
            _context.ProductModelOffInDateDetailsOffs.Where(x => x.ID == Request.ProductModelOffInDateDetailsOffId).FirstOrDefault();
        if (productModelOffInDateDetailsOff != null)
        {
            productModelOffInDateDetailsOff.RemoveDateTime = DateTime.Now;
            productModelOffInDateDetailsOff.IsDeleted = true;
        }
        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = "Delete was successful"
        };
    }
}