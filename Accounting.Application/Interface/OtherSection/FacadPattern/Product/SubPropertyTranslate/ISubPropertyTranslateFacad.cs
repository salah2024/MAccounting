using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.UpdateSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetSubPropertyTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.SubPropertyTranslate;

public interface ISubPropertyTranslateFacad
{
    IGetAllSubPropertyTranslateService getAllSubPropertyTranslateService { get; }
    IInsertSubPropertyTranslateService insertSubPropertyTranslateService { get; }
    IGetSubPropertyTranslateWithIdService getSubPropertyTranslateWithIdService { get; }
    IUpdateSubPropertyTranslateService updateSubPropertyTranslateService { get; }
    IDeleteSubPropertyTranslateService deleteSubPropertyTranslateService { get; }
    IGetAllLanguageForSubPropertyTranslateService getAllLanguageForSubPropertyTranslateService { get; }

}