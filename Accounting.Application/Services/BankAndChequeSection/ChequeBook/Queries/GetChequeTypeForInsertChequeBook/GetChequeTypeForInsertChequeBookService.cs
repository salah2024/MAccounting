using System.Reflection;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;

public class GetChequeTypeForInsertChequeBookService: IGetChequeTypeForInsertChequeBookService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetChequeTypeForInsertChequeBookService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetChequeTypeForInsertChequeBookDto>> GetChequeTypeForInsertChequeBook()
    {
        try
        {
            var GetChequeType =  _context.BaseInfos.Include(b=>b.BaseInfoType).Where(c=>c.BaseInfoType.Name.ToLower()== "chequetype").Select(item=>new ResultGetChequeTypeForInsertChequeBookDto()
            {
                ChequeTypeId = item.ID,
                ChequeTypeName = item.Name
            }).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetChequeTypeForInsertChequeBookDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = GetChequeType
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
            return new ResultDto<List<ResultGetChequeTypeForInsertChequeBookDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetChequeTypeForInsertChequeBookDto>()
            };
        }
    }
}