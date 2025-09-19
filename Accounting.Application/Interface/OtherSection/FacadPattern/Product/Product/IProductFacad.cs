using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Commands.ActiveDeActiveProduct;
using Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProduct;
using Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Commands.InsertNewProduct;
using Accounting.Application.Interface.ProductSection.Product.Commands.InsertProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Commands.UpdateProduct;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetAllProduct;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetCategoryForComboInProduct;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetMediaTypeForProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductForDetails;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductMediaWithId;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.Product;

public interface IProductFacad
{
    IGetGenerateCodeForProductInsertService getGenerateCodeForProductInsertService { get; }
    IGetCategoryForComboInProductService getCategoryForComboInProductService { get; }
    IGetAllProductService getAllProductService { get; }
    IGetProductWithIdService getProductWithIdService { get; }
    IGetProductForDetailsService getProductForDetailsService { get; }
    IInsertNewProductService insertNewProductService { get; }
    IUpdateProductService updateProductService { get; }
    IActiveDeActiveProductService activeDeActiveProductService { get; }
    IInsertProductMediaService insertProductMediaService { get; }
    IGetAllProductMediaService getAllProductMediaService { get; }
    IDeleteProductMediaService deleteProductMediaService { get; }
    IDeleteProductService deleteProductService { get; }
    IGetMediaTypeForProductMediaService getMediaTypeForProductMediaService { get; }
    IGetBrandsForProductInsertService getBrandsForProductInsertService { get; }
    IGetProductMediaWithIdService getProductMediaWithIdService { get; }
}