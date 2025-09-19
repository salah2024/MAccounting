using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BankAndCheque;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;

public class InsertNewBranchBankService: IInsertNewBranchBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewBranchBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewBranchBankDto> InsertNewBranchBank(NewBranchBankFrm request)
    {
        try
        {
            var IsExistBankId = _context.Banks.Any(b => b.ID == request.BankId);
            if (IsExistBankId)
            {
                clsBranchBank branchBank = new clsBranchBank()
                {
                    BranchName = request.BranchName,
                    BankId = request.BankId,
                    Address = request.Address,
                    Code = request.Code,
                    Tel = request.Tel

                };
                _context.BranchBanks.Add(branchBank);
                _context.SaveChanges();
                string strMessage = "insert was done correctly";
                return new ResultDto<ResultInsertNewBranchBankDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = new ResultInsertNewBranchBankDto()
                    {
                        BranchBankId = branchBank.ID
                    }
                };
            }
            else
            {
                string strMessage = "The bank was not found";
                return new ResultDto<ResultInsertNewBranchBankDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultInsertNewBranchBankDto()
						
                };
            }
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
            return new ResultDto<ResultInsertNewBranchBankDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewBranchBankDto()

            };
        }

    }
}