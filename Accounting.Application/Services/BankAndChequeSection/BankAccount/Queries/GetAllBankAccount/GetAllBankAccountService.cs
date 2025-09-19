using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;

public class GetAllBankAccountService: IGetAllBankAccountService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetAllBankAccountService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBankAccountDto>> GetAllBankAccount(RequestGetAllBankAccountDto request)
    {
        try
        {
            int rowsCount = 0;
            List<ResultGetAllBankAccountDto> lstAllBankAccount = new List<ResultGetAllBankAccountDto>();
            var qryGetAllBankAccount = _context.BankAccounts.Include(b => b.BranchBank).ThenInclude(c => c.Bank).Select(item => new ResultGetAllBankAccountDto()
            {
                BranchBankId = item.BranchBankId,
                BranchBankName = item.BranchBank.BranchName,
                BankName = item.BranchBank.Bank.BankName,
                BankId = item.BranchBank.Bank.ID,
                AccountTypeId = item.AccountTypeId,
                AccountTypeName = item.AccountType.Name,
                AccountNumber = item.AccountNum,
                StartDate = item.StartDate,
                IsActive = item.IsActive,
                Benefit = item.Benefit,
                BankAccountId = item.ID

            }).AsQueryable();
            if (request.BranchBankId == null && request.BankId == null)
            {
                    
            }
            else if (request.BranchBankId != null && request.BankId == null)
            {
                qryGetAllBankAccount = qryGetAllBankAccount.Where(x => x.BranchBankId == request.BranchBankId);
            }
            else if (request.BankId != null && request.BranchBankId == null)
            {
                qryGetAllBankAccount = qryGetAllBankAccount.Where(x=>x.BankId==request.BankId);
            }

            string[] strParameter = request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = request.parameterAndSearchValue.SearchValue;
				

            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                    
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "AccountNumber":
                        {
                            qryGetAllBankAccount = qryGetAllBankAccount.Where(b => b.AccountNumber.Contains(strSearchValue));
                            break;
                        }
                        default:
                            break;
                    }
                }
            }
            lstAllBankAccount = qryGetAllBankAccount.ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllBankAccountDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = lstAllBankAccount,
                ListCount = lstAllBankAccount.Count
            };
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
            return new ResultDto<List<ResultGetAllBankAccountDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllBankAccountDto>()
            };
        }

    }
}