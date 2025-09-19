using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroupIraq;

public class InsertCustomerInGroupIraqService : IInsertCustomerInGroupIraqService
{
    private readonly IDataBaseContext _context;
    public InsertCustomerInGroupIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
    }

    public ResultDto InsertCustomerInGroupIraq(RequestInsertCustomerInGroupIraqDto Request)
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

        string strMessage = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
        return new ResultDto()
        {
            IsSuccess = true,
            Message = strMessage
        };
    }
}