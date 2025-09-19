using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;

public class GetBranchBankWithIdService: IGetBranchBankWithIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetBranchBankWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetBranchBankWithIdDto> GetBranchBankWithId(RequestGetBranchBankWithIdDto request)
    {
        try
        {
            var getBranchBank = _context.BranchBanks.Where(b => b.ID == request.BranchBankId).Select(item =>
                new ResultGetBranchBankWithIdDto()
                {
                    BranchName = item.BranchName,
                    BankId = item.BankId,
                    Address = item.Address,
                    Code = item.Code,
                    Tel = item.Tel
                });
            if (getBranchBank != null)
            {
                string strMessage = "The record found";
                return new ResultDto<ResultGetBranchBankWithIdDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = getBranchBank.FirstOrDefault()
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultGetBranchBankWithIdDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultGetBranchBankWithIdDto()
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
            return new ResultDto<ResultGetBranchBankWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetBranchBankWithIdDto()
            };
        }
    }
}