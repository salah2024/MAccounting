using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.DeleteStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.UpdateStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetAllStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.DeleteStorehouseArrangement;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.DeleteStorehouseArrangementWithStorehouseId;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.InsertNewStorehouseArrangement;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.UpdateStorehouseArrangement;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetGenerateCodeForStorehouseArrangementInsert;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementForDetails;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;

public interface IStorehouseFacad
{
    IInsertNewStorehouseService insertNewStorehouseService { get; }
    IUpdateStorehouseService updateStorehouseService { get; }
    IDeleteStorehouseService deleteStorehouseService { get; }
    IGetGenerateCodeForStorehouseInsertService getGenerateCodeForStorehouseInsertService { get; }
    IGetAllStorehouseService getAllStorehouseService { get; }
    IGetStorehouseForDetailsService getStorehouseForDetailsService { get; }
    IGetStorehouseWithIdService getStorehouseWithIdService { get; }
    IInsertNewStorehouseArrangementService insertNewStorehouseArrangementService { get; }
    IUpdateStorehouseArrangementService updateStorehouseArrangementService { get; }
    IDeleteStorehouseArrangementService deleteStorehouseArrangementService { get; }
    IDeleteStorehouseArrangementWithStorehouseIdService deleteStorehouseArrangementWithStorehouseIdService { get; }
    IGetAllStorehouseArrangementWithStorehouseIdService getAllStorehouseArrangementWithStorehouseIdService { get; }
    IGetStorehouseArrangementForDetailsService getStorehouseArrangementForDetailsService { get; }
    IGetStorehouseArrangementWithIdService getStorehouseArrangementWithIdService { get; }
    IGetGenerateCodeForStorehouseArrangementInsertService getGenerateCodeForStorehouseArrangementInsertService { get; }

}