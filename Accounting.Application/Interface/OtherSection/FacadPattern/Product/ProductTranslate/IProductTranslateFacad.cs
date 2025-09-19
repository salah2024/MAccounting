using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.InsertProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.UpdateProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllLanguageForProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductTranslate;

public interface IProductTranslateFacad
{
    IGetAllProductTranslateService getAllProductTranslateService { get; }
    IInsertProductTranslateService insertProductTranslateService { get; }
    IGetProductTranslateWithIdService getProductTranslateWithIdService { get; }
    IUpdateProductTranslateService updateProductTranslateService { get; }
    IDeleteProductTranslateService deleteProductTranslateService { get; }
    IGetAllLanguageForProductTranslateService getAllLanguageForProductTranslateService { get; }

}