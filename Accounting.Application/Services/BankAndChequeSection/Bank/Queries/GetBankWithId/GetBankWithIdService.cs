using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankWithId;

public class GetBankWithIdService: IGetBankWithIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetBankWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetBankWithIdDto> GetBankWithId(RequestGetBankWithIdDto request)
    {
        try
        {
            var getBank = _context.Banks.Where(b => b.ID == request.BankId).Select(item =>
                new ResultGetBankWithIdDto()
                {
                    BankName = item.BankName,
                    Address = item.Address,
                    Description = item.Description
                });
            if (getBank != null)
            {
                string strMessage = "The record found";
                return new ResultDto<ResultGetBankWithIdDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = getBank.FirstOrDefault()
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultGetBankWithIdDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultGetBankWithIdDto()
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
            return new ResultDto<ResultGetBankWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetBankWithIdDto()
            };
        }
    }
}