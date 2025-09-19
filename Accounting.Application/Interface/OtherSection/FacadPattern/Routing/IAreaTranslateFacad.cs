using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.UpdateAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface IAreaTranslateFacad
{
    IInsertAreaTranslateService insertAreaTranslateService { get; }

    IUpdateAreaTranslateService updateAreaTranslateService { get; }

    IDeleteAreaTranslateService deleteAreaTranslateService { get; }

    IGetAllAreaTranslateService getAllAreaTranslateService { get; }

    IGetAllLanguageForAreaTranslateService getAllLanguageForAreaTranslateService { get; }

    IGetAreaTranslateWithIdService getAreaTranslateWithIdService { get; }
}