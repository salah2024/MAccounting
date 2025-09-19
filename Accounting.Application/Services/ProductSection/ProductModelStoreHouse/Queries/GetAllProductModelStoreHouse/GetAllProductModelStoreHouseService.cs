using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllProductModelStoreHouse;

public class GetAllProductModelStoreHouseService : IGetAllProductModelStoreHouseService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllProductModelStoreHouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllProductModelStoreHouseDto>> GetAllProductModelStorehouse(RequestGetAllProductModelStoreHouseDto Request)
    {
        List<ResultGetAllProductModelStoreHouseDto> lstProductModelStoreHouse =
            _context.ProductModelStorehouses.Include(x=>x.ProductModelStorehouseMaxMinAndOrderPoints).Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .Select(x => new ResultGetAllProductModelStoreHouseDto()
                {
                    Id = x.ID,
                    StorehouseArrangementName = x.Storehouse.Name,
                    MaxValue = x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault() != null ? x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault().MaxValue : 0,
                    MinValue = x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault() != null ? x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault().MinValue : 0,
                    OrderPointValue = x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault() != null ? x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault().OrderPointValue : 0,
                    UnitName = x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault() != null ? x.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault().Unit.Name : ""
                }).ToList();
        return new ResultDto<List<ResultGetAllProductModelStoreHouseDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstProductModelStoreHouse,
            ListCount = lstProductModelStoreHouse.Count
        };
    }
}