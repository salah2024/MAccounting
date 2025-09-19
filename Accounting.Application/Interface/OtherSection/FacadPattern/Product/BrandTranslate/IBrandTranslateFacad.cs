using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.UpdateBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.BrandTranslate;

public interface IBrandTranslateFacad
{
    IGetAllBrandTranslateService getAllBrandTranslateService { get; }
    IInsertBrandTranslateService insertBrandTranslateService { get; }
    IGetBrandTranslateWithIdService getBrandTranslateWithIdService { get; }
    IUpdateBrandTranslateService updateBrandTranslateService { get; }
    IDeleteBrandTranslateService deleteBrandTranslateService { get; }
    IGetAllLanguageForBrandTranslateService getAllLanguageForBrandTranslateService { get; }
}