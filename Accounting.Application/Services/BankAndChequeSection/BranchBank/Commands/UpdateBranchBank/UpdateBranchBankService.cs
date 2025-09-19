using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.UpdateBranchBank;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.UpdateBranchBank;

public class UpdateBranchBankService: IUpdateBranchBankService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateBranchBankService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateBranchBank(UpdateBranchBankFrm request)
    {
        try
        {
            var getBranchBank = _context.BranchBanks.FirstOrDefault(b => b.ID == request.BranchBankId);
            if (getBranchBank != null)
            {
                getBranchBank.ID = request.BranchBankId;
                getBranchBank.Address = request.Address;
                getBranchBank.Code = request.Code;
                getBranchBank.Tel = request.Tel;
                getBranchBank.UpdateDateTime = DateTime.Now;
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