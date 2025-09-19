using System.Reflection;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;

public class GetAllBranchBankForComboInChequeBookService: IGetAllBranchBankForComboInChequeBookService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllBranchBankForComboInChequeBookService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBranchBankForComboInChequeBookDto>> GetAllBranchBankForComboInChequeBook(RequestGetAllBranchBankForComboInChequeBookDto request)
    {
        try
        {
            var getBranchBank = _context.BranchBanks.Where(b => b.BankId == request.BankId).Select(item =>
                new ResultGetAllBranchBankForComboInChequeBookDto()
                {
                    BranchBankId = item.ID,
                    BranchName = item.BranchName
                }).ToList();

            if (getBranchBank != null)
            {
                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllBranchBankForComboInChequeBookDto>>()
                {
                    IsSuccess = true,
                    Message =strMessage,
                    Data = getBranchBank
                };
            }
            else
            {
                string strMessage = "record was not found";
                return new ResultDto<List<ResultGetAllBranchBankForComboInChequeBookDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultGetAllBranchBankForComboInChequeBookDto>()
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
            return new ResultDto<List<ResultGetAllBranchBankForComboInChequeBookDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllBranchBankForComboInChequeBookDto>()
            };
        }
    }
}