using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerInGroup;

public class InsertCustomerInGroupService: IInsertCustomerInGroupService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertCustomerInGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertCustomerInGroup(RequestInsertCustomerInGroupDto Request)
    {
        try
        {
            Guid UserId = Request.CustomerId;
            var AllUserInfoUserGroups = _context.UserInfoUserGroups.Where(x => x.UserInfoId == UserId).ToList();
            foreach (var item in AllUserInfoUserGroups)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
            }

            foreach (var item in Request.lstGroupId)
            {
                clsUserInfoUserGroup userInfoUserGroup = new clsUserInfoUserGroup()
                {
                    UserInfoId = Request.CustomerId,
                    UserGroupId = item,
                };
                _context.UserInfoUserGroups.Add(userInfoUserGroup);
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto()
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