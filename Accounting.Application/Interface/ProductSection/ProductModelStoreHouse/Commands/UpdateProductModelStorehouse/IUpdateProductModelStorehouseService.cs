using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.UpdateProductModelStorehouse;

public interface IUpdateProductModelStorehouseService
{
    ResultDto UpdateProductModelStorehouse(UpdateProductModelStorehouseFrm reqFrm);
}