using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.InsertNewBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.Bank.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BankAndCheque;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Commands.InsertNewBank;

public class InsertNewBankService: IInsertNewBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertNewBankDto> InsertNewBank(NewBankFrm request)
    {
        try
        {
            clsBank bank = new clsBank()
            {
                BankName = request.BankName,
                Address = request.Address,
                Description = request.Description
            };
            _context.Banks.Add(bank);
            _context.SaveChanges();
            string strMessage = "insert was done correctly";
            return new ResultDto<ResultInsertNewBankDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewBankDto()
                {
                    BankId = bank.ID
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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
            return new ResultDto<ResultInsertNewBankDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewBankDto()
					
            };
        }
    }
}