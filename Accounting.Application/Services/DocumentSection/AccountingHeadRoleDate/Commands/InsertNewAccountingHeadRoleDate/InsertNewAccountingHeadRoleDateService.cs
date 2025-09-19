using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.InsertNewAccountingHeadRoleDate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.AccountingHeadRole;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.InsertNewAccountingHeadRoleDate;



public class InsertNewAccountingHeadRoleDateService: IInsertNewAccountingHeadRoleDateService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewAccountingHeadRoleDateService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertNewAccountingHeadRoleDateDto> InsertNewAccountingHeadRoleDate(NewAccountingHeadRoleDateFrm reqFrm)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            clsAccountingHeadRolesDate accountingHeadRolesDate = new clsAccountingHeadRolesDate()
            {
                AccountingHeadRoleId = reqFrm.AccountingHeadRoleId,
                FromDate = reqFrm.FromDate,
                ToDate = reqFrm.ToDate,
                DaysNum = reqFrm.DaysNum
            };
            _context.AccountingHeadRolesDates.Add(accountingHeadRolesDate);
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
            return new ResultDto<ResultInsertNewAccountingHeadRoleDateDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewAccountingHeadRoleDateDto()
                {
                    AccountingHeadRoleDateId = accountingHeadRolesDate.ID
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
            return new ResultDto<ResultInsertNewAccountingHeadRoleDateDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewAccountingHeadRoleDateDto()
                    
            };
        }
    }
}