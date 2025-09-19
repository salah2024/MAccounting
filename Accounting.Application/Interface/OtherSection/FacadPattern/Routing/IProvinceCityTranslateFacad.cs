using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.InsertProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.UpdateProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetProvinceCityTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface IProvinceCityTranslateFacad
{
    IInsertProvinceCityTranslateService insertProvinceCityTranslateService { get; }

    IUpdateProvinceCityTranslateService updateProvinceCityTranslateService { get; }

    IDeleteProvinceCityTranslateService deleteProvinceCityTranslateService { get; }

    IGetAllLanguageForProvinceCityTranslateService getAllLanguageForProvinceCityTranslateService { get; }

    IGetAllProvinceCityTranslateService getAllProvinceCityTranslateService { get; }

    IGetProvinceCityTranslateWithIdService getProvinceCityTranslateWithIdService { get; }






}