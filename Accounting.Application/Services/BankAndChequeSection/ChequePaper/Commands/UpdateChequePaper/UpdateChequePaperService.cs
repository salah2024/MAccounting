using System.Reflection;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Commands.UpdateChequePaper;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Commands.UpdateChequePaper;

public class UpdateChequePaperService: IUpdateChequePaperService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateChequePaperService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateChequePaper(UpdateChequePaperFrm request)
    {
        try
        {
            var result = _context.ChequePapers.FirstOrDefault(c => c.ID == request.ChequePaperId);
            if (result != null)
            {
                result.StatusId = request.StatusId;
                result.SerialNumber = request.SerialNumber;
                result.ShenaseSayadi = request.ShenaseSayadi;
                _context.SaveChanges();
                string strMessage = "insert was done correctly";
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
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}