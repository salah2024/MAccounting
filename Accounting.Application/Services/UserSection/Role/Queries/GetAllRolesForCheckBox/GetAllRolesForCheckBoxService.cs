using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Role.Queries.GetAllRolesForCheckBox;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Role.Queries.GetAllRolesForCheckBox;

public class GetAllRolesForCheckBoxService: IGetAllRolesForCheckBoxService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllRolesForCheckBoxService(IDataBaseContext context)//, IAppLogService appLogService)
    {
        _context = context;
        //_appLogService = appLogService;
    }
    public ResultDto<List<ResultAllRolesForCheckBoxDto>> GetAllRoles(ResultGetTokenDto resultGetTokenDto)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            int rowsCount = 0;
            var qryAllRole = _context.Roles.Select(p => new ResultAllRolesForCheckBoxDto()
            {
                Id = p.Id,
                Name = p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                    p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId).Name : p.Name,
                    
            }).AsQueryable();
            List<ResultAllRolesForCheckBoxDto> lstAllRoles = new List<ResultAllRolesForCheckBoxDto>();
            string strMessage = "The list was returned correctly";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Information,
                ApplicationName = "Information"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            lstAllRoles = qryAllRole.ToList();
            return new ResultDto<List<ResultAllRolesForCheckBoxDto>>()
            {
                Data = lstAllRoles,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        catch (Exception ex)
        {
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

            return new ResultDto<List<ResultAllRolesForCheckBoxDto>>()
            {
                Data = new List<ResultAllRolesForCheckBoxDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}