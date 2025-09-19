using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAllNatureAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllNatureAccountGroup;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllNatureForAccountGroup;

public class GetAllNatureForAccountGroupService: IGetAllNatureAccountGroupService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllNatureForAccountGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllNatureForAccountGroupDto>> GetAllNatureAccountGroup()
    {
        try
        {
            List<ResultAllNatureForAccountGroupDto> result =
                _context.BaseInfos.Include(b => b.BaseInfoType).Where(s=>s.BaseInfoType.Name == "Nature")
                    .Select(x => new ResultAllNatureForAccountGroupDto()
                    {
                        NatureId = x.ID,
                        Name = x.Name,
                        Order=x.Order
                    }).OrderBy(x=>x.Order).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultAllNatureForAccountGroupDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = result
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
            return new ResultDto<List<ResultAllNatureForAccountGroupDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultAllNatureForAccountGroupDto>()
            };
        }
    }
}