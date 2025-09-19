using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.DeleteMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.InsertMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.UpdateMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetAllMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetMenuTranslateWithId;
using Accounting.Application.Interface.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.MenuTranslate;

public interface IMenuTranslateFacad
{
    IGetAllMenuTranslateService getAllMenuTranslateService { get; }
    IInsertMenuTranslateService insertMenuTranslateService { get; }
    IGetMenuTranslateWithIdService getMenuTranslateWithIdService { get; }
    IUpdateMenuTranslateService updateMenuTranslateService { get; }
    IDeleteMenuTranslateService deleteMenuTranslateService { get; }
    IGetAllLanguageForMenuTranslateService getAllLanguageForMenuTranslateService { get; }
}