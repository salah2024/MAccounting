using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetProductModelStoreHouseWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetProductModelStoreHouseWithId;

public class GetProductModelStoreHouseWithIdService: IGetProductModelStoreHouseWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetProductModelStoreHouseWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetProductModelStorehouseWithIdDto> GetProductModelStoreHouseWithId(RequestProductModelStorehouseWithIdDto Request)
    {
        try
        {
            var ProductModelStorehouses = _context.ProductModelStorehouses.Where(x => x.ID == Request.ProductModelStorehouseId)
                .Select(x => new ResultGetProductModelStorehouseWithIdDto()
                {
                    Id=x.ID,
                    StoreHouseId=x.StorehouseId
                }).AsQueryable();
            if (ProductModelStorehouses.Count() != 0)
            {
                ResultGetProductModelStorehouseWithIdDto ResultProductModelStorehouseWithId = ProductModelStorehouses.FirstOrDefault();
                return new ResultDto<ResultGetProductModelStorehouseWithIdDto>()
                {
                    Data = ResultProductModelStorehouseWithId,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultGetProductModelStorehouseWithIdDto>()
                {
                    Data = new ResultGetProductModelStorehouseWithIdDto(),
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);

            string strMessage = "An error occurred while getting record info";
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

            return new ResultDto<ResultGetProductModelStorehouseWithIdDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}