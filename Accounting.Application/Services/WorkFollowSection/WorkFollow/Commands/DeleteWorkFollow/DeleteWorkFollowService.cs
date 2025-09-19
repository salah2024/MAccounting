using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;

public class DeleteWorkFollowService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IDeleteWorkFollowService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto DeleteWorkFollow(RequestDeleteWorkFollowDto request)
    {
        var result = _context.WorkFollows.FirstOrDefault(c => c.ID == request.WorkFollowId);
        if (result != null)
        {
            bool blnCheck = _context.WorkFollowEvents.Any(c => c.WorkFollowId == request.WorkFollowId);
            if (!blnCheck)
            {
                result.IsDeleted = true;
                result.RemoveDateTime = _now;
                result.DeleterId = _userId;
                _context.SaveChanges();
                string strMessage = ConstantKeys.DeleteDoneSuccessfully;  //"Delete was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage//حذف با موفقیت انجام شد
                };
            }
            else
            {
                string strMessage = ConstantKeys.WorkFollowWasUsed; //"the WorkFollow was used,can not delete it";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage//رکورد یافت نشد
            };
        }
    }
}