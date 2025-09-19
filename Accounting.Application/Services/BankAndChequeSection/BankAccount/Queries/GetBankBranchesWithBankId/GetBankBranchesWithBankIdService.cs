using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;

public class GetBankBranchesWithBankIdService: IGetBankBranchesWithBankIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetBankBranchesWithBankIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetBankBranchesWithBankIdDto> GetBankBranchesWithBankId(RequestGetBankBranchesWithBankIdDto request)
    {
        try
        {
            var result = _context.BranchBanks.Where(c => c.ID == request.BankId).Select(item =>
                new ResultGetBankBranchesWithBankIdDto()
                {
                    Address = item.Address,
                    BankId = item.BankId,
                    BranchBankId = item.ID,
                    Tel = item.Tel,
                    Code = item.Code,
                    BranchName = item.BranchName
                }).FirstOrDefault();

            string strMessage = "The list was returned correctly";
            return new ResultDto<ResultGetBankBranchesWithBankIdDto>()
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
            return new ResultDto<ResultGetBankBranchesWithBankIdDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultGetBankBranchesWithBankIdDto()
            };
        }
    }
}