using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;

public class InsertNewPropertySubPropertyService:IInsertNewPropertySubPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewPropertySubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertNewPropertySubProperty(NewPropertySubPropertyFrm reqFrm)
    {
        try
        {
            List<clsPropertySubProperty> lstPropertySubProperty = _context.PropertySubProperties.Where(x => x.PropertyId == reqFrm.PropertyId).ToList();
            if (lstPropertySubProperty.Count!=0)
            {
                foreach (var item in lstPropertySubProperty)
                {
                    item.RemoveDateTime = DateTime.Now;
                    item.IsDeleted = true;
                }
            }
            foreach (var item in reqFrm.lstSubPropertyIds)
            {
                clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                {
                    PropertyId = reqFrm.PropertyId,
                    SubPropertyId=item.SubPropertyId,
                };
                _context.PropertySubProperties.Add(PropertySubProperty);
            }
            _context.SaveChanges();

            return new ResultDto()
            {
                IsSuccess = true,
                Message = "insert was Success",
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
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
                Message = strMessage,
            };
        }
    }
}