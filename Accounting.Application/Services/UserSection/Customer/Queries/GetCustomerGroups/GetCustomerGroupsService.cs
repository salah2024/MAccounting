using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGroups;

public class GetCustomerGroupsService: IGetCustomerGroupsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerGroupsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultCustomerGroupsDto>> GetCustomerGroups(RequestCustomerGroupsDto Request, ResultGetTokenDto reqFrm)
    {
        try
        {
            var languageId = Guid.Parse(reqFrm.LanguageId);
            List<ResultCustomerGroupsDto> ResultUserInfoUserGroups = _context.UserInfoUserGroups
                .Include(x => x.UserGroup).ThenInclude(x=>x.UserGroupTranslates).Where(x => x.UserInfoId == Request.CustomerId)
                .Select(p => new ResultCustomerGroupsDto()
                {
                    GroupId = p.UserGroup.ID,
                    GroupName = p.UserGroup.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == languageId) !=null ?
                        p.UserGroup.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == languageId).Name : p.UserGroup.Name,
                    Description = p.UserGroup.Description,
                }).ToList();

            return new ResultDto<List<ResultCustomerGroupsDto>>()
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

            return new ResultDto<List<ResultCustomerGroupsDto>>()
            {
                Data = new List<ResultCustomerGroupsDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}