using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyForProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyInProperty;

public class GetAllSubPropertyForPropertyService: IGetAllSubPropertyForPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllSubPropertyForPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllSubPropertyForPropertyDto>> GetAllSubPropertyForProperty()
    {
        try
        {
            var qurGetAllSubProperty = _context.SubProperties.Select(x => new ResultGetAllSubPropertyForPropertyDto()
            {
                Id = x.ID,
                Name = x.Name,
                Description = x.Description,
            }).ToList();
            var result = qurGetAllSubProperty.ToList();
            return new ResultDto<List<ResultGetAllSubPropertyForPropertyDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = result.Count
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
            return new ResultDto<List<ResultGetAllSubPropertyForPropertyDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null,
                ListCount = 0
            };
        }
    }
}