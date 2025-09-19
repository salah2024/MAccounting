using Accounting.Application.Services.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModelStock.Commands.DeleteProductModelStockOffInDate;

public interface IDeleteProductModelStockOffInDateService
{
    ResultDto DeleteProductModelStockOffInDate(RequestDeleteProductModelStockOffInDateDto Request);
}