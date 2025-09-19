using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;

public class GetAllBankForInsertBranchBankService: IGetAllBankForInsertBranchBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllBankForInsertBranchBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBankForInsertBranchBankDto>> GetAllBankForInsertBranchBank()
    {
        try
        {
            var result = _context.Banks.Select(item => new ResultGetAllBankForInsertBranchBankDto()
            {
                BankId = item.ID,
                BankName = item.BankName,
                Address = item.Address,
                Description = item.Description
            }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllBankForInsertBranchBankDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = result,
                ListCount = result.Count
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
            return new ResultDto<List<ResultGetAllBankForInsertBranchBankDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllBankForInsertBranchBankDto>()
					
            };
        }
    }
}