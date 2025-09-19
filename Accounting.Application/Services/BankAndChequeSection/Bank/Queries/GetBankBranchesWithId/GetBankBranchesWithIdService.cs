using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;

public class GetBankBranchesWithIdService: IGetBankBranchesWithIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetBankBranchesWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetBankBranchesWithIdDto> GetBankBranchesWithId(RequestGetBankBranchesWithIdDto request)
    {
        try
        {
            var result = _context.Banks.Include(b => b.BranchBanks).Where(c => c.ID == request.BankId).Select(item =>
                new ResultGetBankBranchesWithIdDto()
                {
                    BankId = item.ID,
                    BankName = item.BankName,
                    Address = item.Address,
                    Description = item.Description,
                    LstBranchBank = item.BranchBanks.Select(item1 => new BranchBankDto()
                    {
                        BranchBankId = item1.ID,
                        BankId = item1.BankId,
                        Address = item1.Address,
                        BranchName = item1.BranchName,
                        Code = item1.Code,
                        Tel = item1.Address
                    }).ToList()
                }).FirstOrDefault();
            string strMessage = "The list was returned correctly";
            return new ResultDto<ResultGetBankBranchesWithIdDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = result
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
            return new ResultDto<ResultGetBankBranchesWithIdDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultGetBankBranchesWithIdDto()
            };
        }
    }
}