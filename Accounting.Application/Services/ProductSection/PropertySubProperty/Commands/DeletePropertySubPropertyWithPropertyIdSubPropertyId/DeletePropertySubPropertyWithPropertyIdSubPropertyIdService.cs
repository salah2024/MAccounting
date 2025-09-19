using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.DeletePropertySubPropertyWithPropertyIdSubPropertyId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.DeletePropertySubPropertyWithPropertyIdSubPropertyId;



public class DeletePropertySubPropertyWithPropertyIdSubPropertyIdService: IDeletePropertySubPropertyWithPropertyIdSubPropertyIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeletePropertySubPropertyWithPropertyIdSubPropertyIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeletePropertySubPropertyWithPropertyIdSubPropertyId(RequestDeletePropertySubPropertyWithPropertyIdSubPropertyIdDto request)
    {
        try
        {
            clsPropertySubProperty PropertySubProperty = _context.PropertySubProperties
                .FirstOrDefault(x => x.PropertyId == request.PropertyId && x.SubPropertyId == request.SubPropertyId);
            if (PropertySubProperty != null)
            {
                var checkIsUsed = _context.ProductModelPropertySubProperties.Any(x => x.PropertySubPropertyId == PropertySubProperty.ID);
                if (checkIsUsed)
                {
                    PropertySubProperty.IsDeleted = true;
                    PropertySubProperty.RemoveDateTime = DateTime.Now;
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
                        Message = "PropertySubProperty Used In other section deletion is not possible"
                    };
                }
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