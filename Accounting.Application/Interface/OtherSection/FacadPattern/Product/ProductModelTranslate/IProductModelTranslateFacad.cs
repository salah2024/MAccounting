using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.InsertProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.UpdateProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllLanguageForProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetProductModelTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelTranslate;

public interface IProductModelTranslateFacad
{
    IGetAllProductModelTranslateService getAllProductModelTranslateService { get; }
    IInsertProductModelTranslateService insertProductModelTranslateService { get; }
    IGetProductModelTranslateWithIdService getProductModelTranslateWithIdService { get; }
    IUpdateProductModelTranslateService updateProductModelTranslateService { get; }
    IDeleteProductModelTranslateService deleteProductModelTranslateService { get; }
    IGetAllLanguageForProductModelTranslateService getAllLanguageForProductModelTranslateService { get; }
}