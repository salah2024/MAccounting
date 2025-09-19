using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.DeleteStorehouse;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Commands.DeleteStorehouse;

public class DeleteStorehouseService: IDeleteStorehouseService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteStorehouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteStorehouse(RequestDeleteStorehouseDto request)
    {
        try
        {
            var result = _context.Storehouses.FirstOrDefault(a => a.ID == request.StorehouseId);
            var resultAddress = _context.StorehouseAddresses.FirstOrDefault(a => a.StorehouseId == request.StorehouseId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;
                resultAddress.IsDeleted = true;
                resultAddress.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                string strMessage = "Delete was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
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