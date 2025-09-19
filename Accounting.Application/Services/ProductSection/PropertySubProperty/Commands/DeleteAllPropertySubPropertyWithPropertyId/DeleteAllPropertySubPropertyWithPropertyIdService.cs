using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.DeleteAllPropertySubPropertyWithPropertyId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.DeleteAllPropertySubPropertyWithPropertyId;



public class DeleteAllPropertySubPropertyWithPropertyIdService: IDeleteAllPropertySubPropertyWithPropertyIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteAllPropertySubPropertyWithPropertyIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteAllPropertySubPropertyWithPropertyId(RequestDeleteAllPropertySubPropertyWithPropertyIdDto request)
    {
        try
        {
            List<clsPropertySubProperty> lstPropertySubProperty = _context.PropertySubProperties
                .Where(x => x.PropertyId == request.PropertyId).ToList();
            if (lstPropertySubProperty != null)
            {
                foreach (var item in lstPropertySubProperty)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = DateTime.Now;
                }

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
                    Message = "record was not found"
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