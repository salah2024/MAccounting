using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllUserGroupForCustomer;

public class GetAllUserGroupForCustomerService: IGetAllUserGroupForCustomerService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllUserGroupForCustomerService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllUserGroupForCustomerDto>> GetAllUserGroupForCustomer(ResultGetTokenDto reqFrm)
    {
        try
        {
            var languageId = Guid.Parse(reqFrm.LanguageId);
            List<ResultGetAllUserGroupForCustomerDto> lstResultGetAllUserGroupForComboDto = _context.UserGroups.Select(x =>
                new ResultGetAllUserGroupForCustomerDto()
                {
                    CustomerGroupId = x.ID,
                    Name = x.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == languageId) != null ?
                        x.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == languageId).Name :x.Name,
                    ParentId=x.ParentId,
                    IsNode = !_context.UserGroups.Any(xx => xx.ParentId == x.ID),
                }).ToList();

            string strMessage = "The list was returned correctly";

            return new ResultDto<List<ResultGetAllUserGroupForCustomerDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = lstResultGetAllUserGroupForComboDto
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

            return new ResultDto<List<ResultGetAllUserGroupForCustomerDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupForCustomerDto>()
            };
        }
    }
}