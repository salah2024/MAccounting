using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertNewProductModelStoreHouse;



public interface IInsertNewProductModelStoreHouseService
{
    ResultDto InsertNewProductModelStoreHouse(NewProductModelStoreHouseFrm reqFrm);
}