using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.UpdatePropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllLanguageForPropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetPropertyTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.PropertyTranslate;

public interface IPropertyTranslateFacad
{
    IGetAllPropertyTranslateService getAllPropertyTranslateService { get; }
    IInsertPropertyTranslateService insertPropertyTranslateService { get; }
    IGetPropertyTranslateWithIdService getPropertyTranslateWithIdService { get; }
    IUpdatePropertyTranslateService updatePropertyTranslateService { get; }
    IDeletePropertyTranslateService deletePropertyTranslateService { get; }
    IGetAllLanguageForPropertyTranslateService getAllLanguageForPropertyTranslateService { get; }

}