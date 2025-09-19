using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;

public class GetSocialNumberTypeForUpdateCustomerService: IGetSocialNumberTypeForUpdateCustomerService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetSocialNumberTypeForUpdateCustomerService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetSocialNumberTypeForUpdateCustomerDto>> GetSocialNumberTypeForUpdateCustomer()
    {
        try
        {
            var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "socialnumbertype")
                .Select(x => new ResultGetSocialNumberTypeForUpdateCustomerDto()
                {
                    Id = x.ID,
                    Name = x.Name,
                    Order = x.Order
                }).OrderBy(x => x.Order).ToList();

            return new ResultDto<List<ResultGetSocialNumberTypeForUpdateCustomerDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = BaseInfo,
                ListCount = BaseInfo.Count()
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
            return new ResultDto<List<ResultGetSocialNumberTypeForUpdateCustomerDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetSocialNumberTypeForUpdateCustomerDto>(),
                ListCount = 0
            };
        }
    }
}

public class ResultGetSocialNumberTypeForUpdateCustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Order { get; set; }
}