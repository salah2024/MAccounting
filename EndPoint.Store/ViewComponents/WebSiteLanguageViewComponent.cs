using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Language;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class WebSiteLanguageViewComponent:ViewComponent
{
    private readonly IStoreLanguageFacad _storeLanguageFacad;
    public WebSiteLanguageViewComponent(IStoreLanguageFacad storeLanguageFacad)
    {
        _storeLanguageFacad = storeLanguageFacad;
    }

    public IViewComponentResult Invoke()
    {
        var Result = _storeLanguageFacad.storeGetAllLanguagesService.StoreGetAllLanguages();
        if (Result.IsSuccess)
        {
            return View("", Result.Data);
        }
        else
        {
            return View();
        }
    }
}