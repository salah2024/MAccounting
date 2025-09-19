using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.AccountingHeadRole;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;

public class InsertNewAccountingHeadRoleService: IInsertNewAccountingHeadRoleService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewAccountingHeadRoleService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertNewAccountingHeadRoleDto> InsertNewAccountingHeadRole(NewAccountingHeadRoleFrm reqFrm)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            clsAccountingHeadRoles accountingHeadRoles = new clsAccountingHeadRoles()
            {
                RoleId = reqFrm.RoleId,
                AccountingHeadId = reqFrm.AccountingHeadId
            };
            _context.AccountingHeadRoles.Add(accountingHeadRoles);
            _context.SaveChanges();
            string strMessage = "insert was done correctly";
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
            return new ResultDto<ResultInsertNewAccountingHeadRoleDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewAccountingHeadRoleDto()
                {
                    AccountingHeadRoleId = accountingHeadRoles.ID
                }
            };

        }
        catch (Exception ex)
        {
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
            return new ResultDto<ResultInsertNewAccountingHeadRoleDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewAccountingHeadRoleDto()
                   
            };

        }
    }
}