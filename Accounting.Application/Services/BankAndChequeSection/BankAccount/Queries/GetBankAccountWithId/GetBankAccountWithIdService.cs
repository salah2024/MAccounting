using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;

public class GetBankAccountWithIdService: IGetBankAccountWithIdService
{
    private IDataBaseContext _context;
    IAppLogService _appLogService;

    public GetBankAccountWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetBankAccountWithIdDto> GetBankAccountWithId(RequestGetBankAccountWithIdDto request)
    {
        try
        {
            var getBankAccountWithId = _context.BankAccounts.Include(b=>b.BranchBank).ThenInclude(c=>c.Bank).Where(b => b.ID == request.BankAccountId).Select(
                item => new ResultGetBankAccountWithIdDto()
                {
                    AccountNumber = item.AccountNum,
                    AccountTypeId = item.AccountTypeId,
                    Benefit = item.Benefit,
                    BranchBankId = item.BranchBankId,
                    IsActive = item.IsActive,
                    StartDate = item.StartDate,
                    BankId = item.BranchBank.BankId
                });
            if (getBankAccountWithId != null)
            {
                string strMessage = "The record found";
                return new ResultDto<ResultGetBankAccountWithIdDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = getBankAccountWithId.FirstOrDefault()
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultGetBankAccountWithIdDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultGetBankAccountWithIdDto()
                };
            }


        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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
            return new ResultDto<ResultGetBankAccountWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetBankAccountWithIdDto()
            };
        }
    }
}