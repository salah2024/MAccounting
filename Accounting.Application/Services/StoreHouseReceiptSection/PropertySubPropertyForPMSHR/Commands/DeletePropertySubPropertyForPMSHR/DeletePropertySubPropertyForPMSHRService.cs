using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.DeletePropertySubPropertyForPMSHR;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.DeletePropertySubPropertyForPMSHR;



public class DeletePropertySubPropertyForPMSHRService: IDeletePropertySubPropertyForPMSHRService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeletePropertySubPropertyForPMSHRService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeletePropertySubPropertyForPMSHR(RequestDeletePropertySubPropertyForPMSHRDto request)
    {
        try
        {
            var PropertySubPropertyForPMSHR = _context.ProductModelStoreHouseReceiptPropertySubProperties.FirstOrDefault(c => c.ID == request.PropertySubPropertyId);
            if (PropertySubPropertyForPMSHR != null)
            {
                PropertySubPropertyForPMSHR.IsDeleted = true;
                PropertySubPropertyForPMSHR.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Delete was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "No record found"
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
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
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}