using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Queries;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelBarCode;

public interface IProductModelBarCodeFacad
{
    IInsertNewProductModelBarCodeService insertNewProductModelBarCodeService { get; }
    IUpdateProductModelBarCodeService updateProductModelBarCodeService { get; }
    IGetAllProductModelBarCodeService getAllProductModelBarCodeService { get; }
    IGetProductModelBarCodeWithIdService getProductModelBarCodeWithIdService { get; }
    IDeleteProductModelBarCodeService deleteProductModelBarCodeService { get; }
}