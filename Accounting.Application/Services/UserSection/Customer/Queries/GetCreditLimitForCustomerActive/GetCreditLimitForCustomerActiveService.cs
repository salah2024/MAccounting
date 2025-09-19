using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;

public class GetCreditLimitForCustomerActiveService: IGetCreditLimitForCustomerActiveService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetCreditLimitForCustomerActiveService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultCreditLimitForCustomerActiveDto>> GetCreditLimitForCustomerActive(RequestCreditLimitForCustomerActiveDto Request)
    {
        try
        {
            List<ResultCreditLimitForCustomerActiveDto> lstResult =
                _context.CreditLimitForCustomers.Where(x=>x.UserInfoId==Request.UserInfoId && x.IsActive == true)
                    .Select(x => new ResultCreditLimitForCustomerActiveDto()
                    {
                        Amount = x.Amount,
                        //Date = x.Date,
                        IsCash = x.IsCash,
                    }).ToList();
            return new ResultDto<List<ResultCreditLimitForCustomerActiveDto>>
            {
                IsSuccess = true,
                Message = "The record was returned correctly",
                Data = lstResult
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while returning";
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

            return new ResultDto<List<ResultCreditLimitForCustomerActiveDto>>
            {
                IsSuccess = false,
                Data = new List<ResultCreditLimitForCustomerActiveDto>(),
                Message = strMessage
            };
        }
    }
}