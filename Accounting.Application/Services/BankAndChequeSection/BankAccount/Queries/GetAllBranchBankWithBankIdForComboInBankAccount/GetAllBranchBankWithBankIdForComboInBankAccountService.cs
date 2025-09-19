using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;



public class GetAllBranchBankWithBankIdForComboInBankAccountService: IGetAllBranchBankWithBankIdForComboInBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllBranchBankWithBankIdForComboInBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>> GetAllBranchBankWithBankIdForComboInBankAccount(
        RequestGetAllBranchBankWithBankIdForComboInBankAccountDto request)
    {
        try
        {
            var getAllBranchBank = _context.BranchBanks.Where(b => b.BankId == request.BankId).Select(item =>
                new ResultGetAllBranchBankWithBankIdForComboInBankAccountDto()
                {
                    BranchBankId = item.ID,
                    BranchName = item.BranchName
                }).ToList();
            if (getAllBranchBank != null)
            {
                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = getAllBranchBank
                };
            }
            else
            {
                string strMessage = "record was not found";
                return new ResultDto<List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>()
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
            return new ResultDto<List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>()
            };
        }
    }
}