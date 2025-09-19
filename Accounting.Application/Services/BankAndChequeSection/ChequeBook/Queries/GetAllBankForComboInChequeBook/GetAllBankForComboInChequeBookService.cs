using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;

public class GetAllBankForComboInChequeBookService: IGetAllBankForComboInChequeBookService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllBankForComboInChequeBookService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBankForComboInChequeBookDto>> GetAllBankForComboInChequeBook()
    {
        try
        {
            var getAllBank = _context.Banks.Select(item => new ResultGetAllBankForComboInChequeBookDto()
            {
                BankId = item.ID,
                BankName = item.BankName,

            }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllBankForComboInChequeBookDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = getAllBank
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
            return new ResultDto<List<ResultGetAllBankForComboInChequeBookDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllBankForComboInChequeBookDto>()
            };
        }
    }
}