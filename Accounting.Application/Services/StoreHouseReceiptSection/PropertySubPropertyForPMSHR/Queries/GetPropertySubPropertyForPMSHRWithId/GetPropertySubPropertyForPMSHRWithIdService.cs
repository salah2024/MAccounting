using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHRWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHRWithId;



public class GetPropertySubPropertyForPMSHRWithIdService: IGetPropertySubPropertyForPMSHRWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetPropertySubPropertyForPMSHRWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultPropertySubPropertyForPMSHRWithIdDto> GetPropertySubPropertyForPMSHRWithId(RequestPropertySubPropertyForPMSHRWithIdDto Request)
    {
        try
        {
            var ProductModelStoreHouseReceipts = _context.ProductModelStoreHouseReceiptPropertySubProperties
                .Where(x => x.ID == Request.PropertySubPropertyForPMSHRId)
                .Select(x => new ResultPropertySubPropertyForPMSHRWithIdDto()
                {
                    PropertyId = x.PropertySubProperty.PropertyId,
                    SubPropertyId = x.PropertySubProperty.SubPropertyId
                }).AsQueryable();

            if (ProductModelStoreHouseReceipts.Count() != 0)
            {
                string strMessage = "The record found";
                ResultPropertySubPropertyForPMSHRWithIdDto ResultProductModelStoreHouseReceipts = ProductModelStoreHouseReceipts.FirstOrDefault();
                return new ResultDto<ResultPropertySubPropertyForPMSHRWithIdDto>()
                {
                    Data = ResultProductModelStoreHouseReceipts,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultPropertySubPropertyForPMSHRWithIdDto>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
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

            return new ResultDto<ResultPropertySubPropertyForPMSHRWithIdDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}