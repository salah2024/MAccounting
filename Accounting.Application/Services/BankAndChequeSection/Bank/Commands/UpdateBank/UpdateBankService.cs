using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.UpdateBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Application.Services.BankAndChequeSection.Bank.Forms;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Commands.UpdateBank;

public class UpdateBankService: IUpdateBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateBank(UpdateBankFrm request)
    {
			
			
        try
        {
            var getBank = _context.Banks.FirstOrDefault(b => b.ID == request.BankId);
            if (getBank != null)
            {
                getBank.BankName = request.BankName;
                getBank.Address = request.Address;
                getBank.Description = request.Description;
                getBank.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();
                string strMessage = "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };

            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}