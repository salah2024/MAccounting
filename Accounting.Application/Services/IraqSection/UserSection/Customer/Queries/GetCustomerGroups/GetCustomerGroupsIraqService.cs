using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGroupsIraq;

public class GetCustomerGroupsIraqService: IGetCustomerGroupsIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerGroupsIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultCustomerGroupsIraqDto>> GetCustomerGroupsIraq(RequestCustomerGroupsIraqDto Request, ResultGetTokenDto reqFrm)
    {
        try
        {
            var languageId = Guid.Parse(reqFrm.LanguageId);
            List<ResultCustomerGroupsIraqDto> ResultUserInfoUserGroups = _context.UserInfoUserGroups
                .Include(x => x.UserGroup).ThenInclude(x=>x.UserGroupTranslates).Where(x => x.UserInfoId == Request.CustomerId)
                .Select(p => new ResultCustomerGroupsIraqDto()
                {
                    GroupId = p.UserGroup.ID,
                    GroupName = p.UserGroup.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == languageId) !=null ?
                        p.UserGroup.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == languageId).Name : p.UserGroup.Name,
                    Description = p.UserGroup.Description,
                }).ToList();

            return new ResultDto<List<ResultCustomerGroupsIraqDto>>()
            {
                Data = ResultUserInfoUserGroups,
                IsSuccess = true,
                Message = "The list was returned correctly",
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while listing";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultCustomerGroupsIraqDto>>()
            {
                Data = new List<ResultCustomerGroupsIraqDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}