using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;

public class GetAllChequeBookService: IGetAllChequeBookService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllChequeBookService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllChequeBookDto>> GetAllChequeBook()
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllChequeBook = _context.ChequeBooks.Select(x => new ResultGetAllChequeBookDto()
            {
                Id = x.ID,
                ChequeTypeName = x.ChequeType.Name,
                BankName = x.BankAccount.BranchBank.Bank.BankName + " - " + x.BankAccount.BranchBank.BranchName,
                AccountNumber = x.BankAccount.AccountNum,
            }).AsQueryable();

            var result = qurGetAllChequeBook.ToList();
            return new ResultDto<List<ResultGetAllChequeBookDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = rowsCount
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
            return new ResultDto<List<ResultGetAllChequeBookDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllChequeBookDto>(),
                ListCount = 0
            };
        }
    }
}