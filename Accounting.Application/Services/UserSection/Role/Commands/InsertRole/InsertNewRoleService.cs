using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Role.Commands.InsertRole;
using Accounting.Application.Services.UserSection.Role.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Role.Commands.InsertRole;

public class InsertNewRoleService : IInsertNewRoleService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertNewRoleService(IDataBaseContext context)//, IAppLogService appLogService)
    {
        _context = context;
        //_appLogService = appLogService;
    }
    public ResultDto<ResultAddNewRoleDto> InsertNewRole(NewRoleFrm request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            clsRole Role = new clsRole()
            {
                Name = request.Name,
                Description = request.Description,
            };
            _context.Roles.Add(Role);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto<ResultAddNewRoleDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data =new ResultAddNewRoleDto(){
                    RoleId= Role.Id,
                }
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while inserting";
            Guid UserId = Guid.NewGuid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultAddNewRoleDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data=new ResultAddNewRoleDto(),
            };
        }
    }
}