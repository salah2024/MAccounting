using Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DisplayBrand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.InsertBrandMedia;
using Accounting.Application.Interface.ProductSection.Brand.Commands.InsertNewBrand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.UpdateBrand;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrand;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandWithId;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;
using Accounting.Application.Interface.Store.Brand.Queries;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.Brand;

public interface IBrandFacad
{
    IGetAllBrandForStoreService getAllBrandForStoreService { get; }
    IInsertNewBrandService insertNewBrandService { get; }
    IUpdateBrandService updateBrandService { get; }
    IInsertBrandMediaService insertBrandMediaService { get; }
    IDeleteBrandService deleteBrandService { get; }
    IDeleteBrandMediaService deleteBrandMediaService { get; }
    IGetAllBrandService getAllBrandService { get; }
    IGetAllBrandMediaService getAllBrandMediaService { get; }
    IGetBrandMediaWithIdService getBrandMediaWithIdService { get; }
    IGetBrandWithIdService getBrandWithIdService { get; }
    IGetMediaTypeForBrandMediaService getMediaTypeForBrandMediaService { get; }
    IDisplayBrandService displayBrandService { get; }
}