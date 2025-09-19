using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllPropertyForComboInMenu;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.Menu.Queries.GetAllPropertyForComboInMenu;

public class GetAllPropertyForComboInMenuService: IGetAllPropertyForComboInMenuService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPropertyForComboInMenuService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPropertyForComboInMenuDto>> GetAllPropertyForComboInMenu()
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllProperty = _context.Properties.Select(x => new ResultGetAllPropertyForComboInMenuDto()
            {
                Id = x.ID,
                Name = x.Name,
                Description = x.Description
            }).ToList();
            if (qurGetAllProperty.Count() > 0)
            {
                var result = qurGetAllProperty.ToList();
                return new ResultDto<List<ResultGetAllPropertyForComboInMenuDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = result,
                    ListCount = rowsCount
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllPropertyForComboInMenuDto>>()
                {
                    IsSuccess = true,
                    Message = "The list is empty",
                    Data = new List<ResultGetAllPropertyForComboInMenuDto>(),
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
            return new ResultDto<List<ResultGetAllPropertyForComboInMenuDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllPropertyForComboInMenuDto>(),
                ListCount = 0
            };
        }
    }
}