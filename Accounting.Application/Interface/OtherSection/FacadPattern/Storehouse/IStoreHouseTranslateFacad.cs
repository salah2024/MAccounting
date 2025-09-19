using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.UpdateStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;

public interface IStoreHouseTranslateFacad
{
    IInsertStorehouseTranslateService insertStorehouseTranslateService { get; }

    IUpdateStorehouseTranslateService updateStorehouseTranslateService { get; }

    IDeleteStorehouseTranslateService deleteStorehouseTranslateService { get; }

    IGetAllStoreHouseTranslateService getAllStoreHouseTranslateService { get; }

    IGetAllLanguageFotStorehouseTranslateService getAllLanguageFotStorehouseTranslateService { get; }

    IGetStoreHouseTranslateWithIdService getStoreHouseTranslateWithIdService { get;}
}