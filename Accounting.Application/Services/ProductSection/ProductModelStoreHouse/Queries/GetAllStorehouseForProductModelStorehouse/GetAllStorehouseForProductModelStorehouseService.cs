using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetAllStorehouseForProductModelStorehouse;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetAllStorehouseForProductModelStorehouse;



public class GetAllStorehouseForProductModelStorehouseService: IGetAllStorehouseForProductModelStorehouseService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllStorehouseForProductModelStorehouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public string GetRouteName(Guid RouteId)
    {
        var routeName = _context.Routes.FirstOrDefault(x => x.ID == RouteId).Name;
        return routeName;
    }
    public ResultDto<List<ResultGetAllStorehouseForProductModelStorehouseDto>> GetAllStorehouseForProductModelStorehouse()
    {
        try
        {
            int rowsCount = 0;
            var lstAllStorehousees = _context.Storehouses
                .Select(p => new ResultGetAllStorehouseForProductModelStorehouseDto()
                {
                    Id = p.ID,
                    ParentId = p.ParentId,
                    Code = p.Code,
                    Name = p.Name,
                    Description = p.Description,
                    Address = p.StorehouseAddress != null ? p.StorehouseAddress.Address + " - " + p.StorehouseAddress.Route.Name + " - " +
                                                            p.StorehouseAddress.Route.Area.Name + " - " + p.StorehouseAddress.Route.Area.ProvinceCity.Name + " - " +
                                                            _context.ProvinceCities.FirstOrDefault(xx => xx.ID == p.StorehouseAddress.Route.Area.ProvinceCity.ParentId).Name
                        : null,
                    Lang = p.StorehouseAddress != null ? p.StorehouseAddress.Lang : 0,
                    Lat = p.StorehouseAddress != null ? p.StorehouseAddress.Lat : 0,
                    Tel = p.StorehouseAddress != null ? p.StorehouseAddress.Tel : null,
                    PostalCode = p.StorehouseAddress != null ? p.StorehouseAddress.PostalCode : null,
                    IsNode = !_context.Storehouses.Any(x => x.ParentId == p.ID)
                }).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllStorehouseForProductModelStorehouseDto>>()
            {
                Data = lstAllStorehousees,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultGetAllStorehouseForProductModelStorehouseDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}