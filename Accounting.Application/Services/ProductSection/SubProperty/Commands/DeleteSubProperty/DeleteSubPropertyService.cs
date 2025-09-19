using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.DeleteSubProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.SubProperty.Commands.DeleteSubProperty;

public class DeleteSubPropertyService: IDeleteSubPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteSubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteSubProperty(RequestDeleteSubPropertyDto request)
    {
        try
        {
            var lstPropertySubProperty = _context.PropertySubProperties.Where(x => x.SubPropertyId == request.Id).ToList();
            List<Guid> lstPropertySubPropertyIds = lstPropertySubProperty.Select(x => x.ID).ToList();
            var checkIsUsed =
                _context.ProductModelPropertySubProperties.Any(x => lstPropertySubPropertyIds.Contains(x.PropertySubPropertyId));

            if (!checkIsUsed)
            {
                var Property =
                    _context.SubProperties.FirstOrDefault(a => a.ID == request.Id);
                if (Property != null)
                {
                    Property.IsDeleted = true;
                    Property.RemoveDateTime = DateTime.Now;
                    foreach (var item in lstPropertySubProperty)
                    {
                        item.RemoveDateTime = DateTime.Now;
                        item.IsDeleted = true;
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
                        Message = "record not found"
                    };
                }
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "SubProperty Used In ProductModel, deletion is not possible"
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