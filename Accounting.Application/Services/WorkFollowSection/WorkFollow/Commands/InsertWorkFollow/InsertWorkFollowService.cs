using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.WorkFollow;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;

public class InsertWorkFollowService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IInsertWorkFollowService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto<ResultInsertNewWorkFollowDto> InsertWorkFollow(WorkFollowForInsertFrm reqFrm)
    {
        List<clsWorkFollowActiveDeActiveDate> GetActiveWorkFollowActiveDeActiveDate =
            _context.WorkFollowActiveDeActiveDates.Include(x => x.WorkFollow)
            .Where(x => x.WorkFollow.WorkFollowTypeId == reqFrm.WorkFollowTypeId && x.EndDate == null).ToList();

        bool blnCheck = false;
        foreach (var item in GetActiveWorkFollowActiveDeActiveDate)
        {
            if (item.Status == true)
            {
                blnCheck = true;
                break;
            }
        }
        if (!blnCheck)
        {
            clsWorkFollow WorkFollow = new clsWorkFollow()
            {
                WorkFollowTypeId = reqFrm.WorkFollowTypeId,
            };
            _context.WorkFollows.Add(WorkFollow);
            clsWorkFollowActiveDeActiveDate workFollowActiveDeActiveDate = new clsWorkFollowActiveDeActiveDate()
            {
                WorkFollowId = WorkFollow.ID,
                Status = true,
                StartDate = _now,
                InsertDateTime = _now,
                CreatorId = _userId
            };
            _context.WorkFollowActiveDeActiveDates.Add(workFollowActiveDeActiveDate);

            if (reqFrm.lstWorkFollowLevel != null)
            {
                foreach (var item in reqFrm.lstWorkFollowLevel)
                {
                    clsWorkFollowLevel workFollowLevel = new clsWorkFollowLevel
                    {
                        WorkFollowId = WorkFollow.ID,
                        ReceiverType = item.ReceiverType,
                        UserReceiverId = item.ReceiverUserId,
                        RoleReceiverId = item.ReceiverRoleId,
                        Order = item.Order,
                    };
                    _context.WorkFollowLevels.Add(workFollowLevel);
                }
            }
            _context.SaveChanges();

            string strMessage = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
            return new ResultDto<ResultInsertNewWorkFollowDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewWorkFollowDto()
                {
                    WorkFollowId = WorkFollow.ID
                }
            };
        }
        else
        {
            string strMessage = ConstantKeys.WorkflowOneActive; //"Each workflow Type can only have one active workflow";
            return new ResultDto<ResultInsertNewWorkFollowDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}