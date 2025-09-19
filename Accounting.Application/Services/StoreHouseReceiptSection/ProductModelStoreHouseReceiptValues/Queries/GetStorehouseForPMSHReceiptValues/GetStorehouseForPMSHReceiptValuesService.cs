using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetStorehouseForPMSHReceiptValues;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouse;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetStorehouseForPMSHReceiptValues;



public class GetStorehouseForPMSHReceiptValuesService : IGetStorehouseForPMSHReceiptValuesService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetStorehouseForPMSHReceiptValuesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private string GetStorehouseAddress(Guid? StorehouseId)
    {
        clsStorehouse Storehouse = _context.Storehouses.Include(x => x.StorehouseAddress).ThenInclude(x => x.Route)
            .ThenInclude(x => x.Area).ThenInclude(x => x.ProvinceCity).Where(x => x.ID == StorehouseId).FirstOrDefault();
        if (Storehouse.ParentId != null)
        {
            return GetStorehouseAddress(Storehouse.ParentId);
        }
        else
        {
            string StorehouseAddress = "";
            if (Storehouse.StorehouseAddress != null)
            {
                StorehouseAddress = _context.ProvinceCities.FirstOrDefault(xx => xx.ID == Storehouse.StorehouseAddress.Route.Area.ProvinceCity.ParentId).Name + " - " +
                                    Storehouse.StorehouseAddress.Route.Area.ProvinceCity.Name + " - " + Storehouse.StorehouseAddress.Route.Area.Name
                                    + " - " + Storehouse.StorehouseAddress.Route.Name + " - " + Storehouse.StorehouseAddress.Address;
            }
            return StorehouseAddress;
        }
    }

    private List<string> GetStorehouse(Guid? StorehouseId, List<string> lst)
    {
        clsStorehouse Storehouse = _context.Storehouses.Where(x => x.ID == StorehouseId).FirstOrDefault();
        if (Storehouse.ParentId != null)
        {
            lst.Add(Storehouse.Name);
            return GetStorehouse(Storehouse.ParentId, lst);
        }
        else
        {
            lst.Add(Storehouse.Name);
            return lst;
        }
    }
    private string GetStorehouseName(Guid? StorehouseId)
    {
        List<string> lst = GetStorehouse(StorehouseId, new List<string>());
        string str = "";
        for (int i = lst.Count - 1; i >= 0; i--)
        {
            if (i != 0)
                str += lst[i] + " - ";
            else
                str += lst[i];
        }
        return str;
    }
    public ResultDto<List<ResultStorehouseForPMSHReceiptValuesDto>> GetStorehouseForPMSHReceiptValues(RequestStorehouseForPMSHReceiptValuesDto Request)
    {
        var ProductModelStorehouses =
            _context.ProductModelStorehouses.Include(x => x.Storehouse)
                .Where(x => x.IsActive == true && x.ProductModelId == Request.ProductModelId).AsEnumerable();

        List<ResultStorehouseForPMSHReceiptValuesDto> lstProductModelStorehouses = ProductModelStorehouses
            .Select(p => new ResultStorehouseForPMSHReceiptValuesDto()
            {
                StorehouseId = p.Storehouse.ID,
                StorehouseName = GetStorehouseName(p.StorehouseId),
                StorehouseAddress = GetStorehouseAddress(p.StorehouseId),
            }).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultStorehouseForPMSHReceiptValuesDto>>()
        {
            Data = lstProductModelStorehouses,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstProductModelStorehouses.Count
        };
    }
}