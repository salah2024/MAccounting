using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUserInfoUserGroup;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.InsertUserInfoUserGroup;

public class InsertUserInfoUserGroupsService: IInsertUserInfoUserGroupsService
{
    private readonly IDataBaseContext _context;
    public InsertUserInfoUserGroupsService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto InsertUserInfoUserGroups(RequestUserInfoUserGroupListForInsertDto Request)
    {
        Guid UserId = Request.UserId;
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
                UserInfoId=Request.UserId,
                UserGroupId=item,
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
}