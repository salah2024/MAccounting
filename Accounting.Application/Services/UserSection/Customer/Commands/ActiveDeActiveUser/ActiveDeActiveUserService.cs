using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Application.Interface.UserSection.Customer.Commands.ActiveDeActiveCustomer;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.CustomerSection.Customer.Commands.UpdateCustomer;

public class ActiveDeActiveCustomerService: IActiveDeActiveCustomerService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ActiveDeActiveCustomerService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto ActiveDeActiveCustomer(ActiveDeActiveCustomerFrm request)
    {
        try
        {
            clsUserInfo CustomerInfo = _context.Users.Where(x => x.Id == request.CustomerId).FirstOrDefault();
            if (CustomerInfo != null)
            {
                CustomerInfo.IsActive = !CustomerInfo.IsActive;
                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "update was done correctly",
                };
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "can not find Customer",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
            Guid CustomerId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = CustomerId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}