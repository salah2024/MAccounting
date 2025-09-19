using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Role.Queries.ViewRoleDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Role.Queries.ViewRoleDetails;

public class ViewRoleDetailsService: IViewRoleDetailsService
{
    private readonly IDataBaseContext _context;
    //private readonly IAppLogService _appLogService;
    public ViewRoleDetailsService(IDataBaseContext context)//, IAppLogService appLogService)
    {
        _context = context;
        //_appLogService = appLogService;
    }
    public ResultDto<ResultRoleForDetailsDto> ViewRoleDetails(RequestRoleForDetailsDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        //LoggedSave loggedSave = new LoggedSave(_appLogService);
        //try
        //{
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryRole = _context.Roles.Where(x=>x.Id == Request.RoleId)
            .Select(p => new ResultRoleForDetailsDto()
            {
                Name = p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                    p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId).Name : p.Name,
                Description = p.Description,
            }).AsQueryable();
        if (qryRole.Count() != 0)
        {
            string strMessage = "The record found";
            //Guid UserId = new Guid();
            //LoggPropertyDto loggProperty = new LoggPropertyDto
            //{
            //    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
            //    Message = strMessage,
            //    Logger = UserId.ToString(),
            //    logLevel = LogLevel.Information,
            //    ApplicationName = "Information"
            //};
            //loggedSave.LoggedSaveMethod(loggProperty);

            ResultRoleForDetailsDto ResultRole = qryRole.FirstOrDefault();
            return new ResultDto<ResultRoleForDetailsDto>()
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
            //loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultRoleForDetailsDto>()
            {
                Data = new ResultRoleForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
        //}
        //catch (Exception ex)
        //{
        //    string strMessage = "An error occurred while getting Details";
        //    Guid UserId = new Guid();
        //    LoggPropertyDto loggProperty = new LoggPropertyDto
        //    {
        //        Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
        //        Message = ex.Message,
        //        Logger = UserId.ToString(),
        //        logLevel = LogLevel.Error,
        //        ApplicationName = "Error"
        //    };
        //    loggedSave.LoggedSaveMethod(loggProperty);

        //    return new ResultDto<ResultRoleForDetailsDto>()
        //    {
        //        Data = new ResultRoleForDetailsDto(),
        //        IsSuccess = false,
        //        Message = strMessage,
        //    };
        //}
    }
}