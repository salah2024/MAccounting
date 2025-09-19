using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.CreditLimitForCustomer;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomer;

public class InsertNewCreditLimitForCustomerService : IInsertNewCreditLimitForCustomerService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertNewCreditLimitForCustomerService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertNewCreditLimitForCustomer(CreditLimitForCustomerFrm Request)
    {
        try
        {
            var AllCreditLimitForCustomer = _context.CreditLimitForCustomers
                .Where(x => x.UserInfoId == Request.UserInfoId && x.IsActive == true).ToList();
            if (AllCreditLimitForCustomer.Count != 0)
            {
                foreach (var item in AllCreditLimitForCustomer)
                {
                    item.IsActive = false;
                    item.UpdateDateTime = DateTime.Now;
                }
            }
            ///////////////
            foreach (var item in Request.lstCreditLimitForCustomer)
            {
                clsCreditLimitForCustomer CreditLimitForCustomer = new clsCreditLimitForCustomer()
                {
                    UserInfoId = Request.UserInfoId,
                    Amount = item.Amount,
                    //Date = item.Date,
                    IsActive = true,
                    IsCash = item.IsCash,
                };
                _context.CreditLimitForCustomers.Add(CreditLimitForCustomer);
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto
            {
                IsSuccess = true,
                Message = strMessage
            };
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
                Message = strMessage
            };
        }
    }
}