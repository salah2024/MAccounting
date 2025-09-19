using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Role.Queries.GetRoleWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Role.Queries.GetRoleWithId;

public class GetRoleWithIdService: IGetRoleWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetRoleWithIdService(IDataBaseContext context)//, IAppLogService appLogService)
    {
        _context = context;
        //_appLogService = appLogService;
    }
    public ResultDto<ResultRoleDto> GetRoleWithId(RequestRoleDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryRole = _context.Roles.Where(x=>x.Id==Request.RoleId)
                .Select(p => new ResultRoleDto()
                {
                    Name = p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                        p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId).Name : p.Name,
                    Description = p.Description,
                }).AsQueryable();
            if (qryRole.Count() != 0)
            {
                string strMessage = "The record found";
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

                ResultRoleDto ResultRole = qryRole.FirstOrDefault();
                return new ResultDto<ResultRoleDto>()
                {
                    Data = ResultRole,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Warning,
                    ApplicationName = "Warning"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto<ResultRoleDto>()
                {
                    Data = new ResultRoleDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record info";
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

            return new ResultDto<ResultRoleDto>()
            {
                Data = new ResultRoleDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}