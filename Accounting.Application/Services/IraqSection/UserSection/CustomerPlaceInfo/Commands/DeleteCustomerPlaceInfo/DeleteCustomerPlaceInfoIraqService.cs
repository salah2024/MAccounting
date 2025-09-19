using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerPlaceInfo;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerPlaceInfoIraq;

public class DeleteCustomerPlaceInfoIraqService: IDeleteCustomerPlaceInfoIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DeleteCustomerPlaceInfoIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteCustomerPlaceInfoIraq(RequestDeleteCustomerPlaceInfoIraqDto Request)
    {
        try
        {
            var CurrentCustomerPlaceInfo = _context.CustomerPlaceInfo.FirstOrDefault(x => x.ID == Request.CustomerPlaceInfoId);
            if (CurrentCustomerPlaceInfo != null)
            {
                CurrentCustomerPlaceInfo.IsDeleted = true;
                CurrentCustomerPlaceInfo.RemoveDateTime = DateTime.Now;
                var CurrentCompanyInfo = _context.CompanyInfos.FirstOrDefault(x => x.CustomerPlaceInfoId == Request.CustomerPlaceInfoId);
                if (CurrentCompanyInfo != null)
                {
                    CurrentCompanyInfo.IsDeleted = true;
                    CurrentCompanyInfo.RemoveDateTime = DateTime.Now;
                }
                _context.SaveChanges();

                string strMessage = "Delete was successful";
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessage,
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

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}