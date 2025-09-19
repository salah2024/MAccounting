using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;

public class GetAllSubPropertyForComboInMenuService: IGetAllSubPropertyForComboInMenuService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllSubPropertyForComboInMenuService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllSubPropertyForComboInMenuDto>>
        GetAllSubPropertyForComboInMenu(RequestGetAllSubPropertyForComboInMenuDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllSubProperty = _context.PropertySubProperties.Where(x => x.PropertyId == Request.PropertyId)
                .Select(x => new ResultGetAllSubPropertyForComboInMenuDto()
                {
                    Id = x.SubProperty.ID,
                    Name = x.SubProperty.Name,
                    Description = x.SubProperty.Description
                }).ToList();
            if (qurGetAllSubProperty.Count() > 0)
            {
                var result = qurGetAllSubProperty.ToList();
                return new ResultDto<List<ResultGetAllSubPropertyForComboInMenuDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = result,
                    ListCount = rowsCount
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllSubPropertyForComboInMenuDto>>()
                {
                    IsSuccess = true,
                    Message = "The list is empty",
                    Data = new List<ResultGetAllSubPropertyForComboInMenuDto>(),
                    ListCount = rowsCount
                };
            }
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
            return new ResultDto<List<ResultGetAllSubPropertyForComboInMenuDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllSubPropertyForComboInMenuDto>(),
                ListCount = 0
            };
        }
    }
}