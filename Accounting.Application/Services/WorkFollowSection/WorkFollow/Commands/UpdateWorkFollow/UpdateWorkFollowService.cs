using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.UpdateWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.WorkFollow;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.UpdateWorkFollow;

public class UpdateWorkFollowService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IUpdateWorkFollowService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto UpdateWorkFollow(WorkFollowForUpdateFrm reqFrm)
    {
        var result = _context.WorkFollows.FirstOrDefault(c => c.ID == reqFrm.WorkFollowId);
        if (result != null)
        {
            result.UpdateDateTime = _now;
            result.UpdaterId = _userId;
            var WorkFollowActiveDeActiveDate = _context.WorkFollowActiveDeActiveDates
                .Where(x => x.WorkFollowId == reqFrm.WorkFollowId && x.Status == true).FirstOrDefault();
            if (WorkFollowActiveDeActiveDate != null)
            {
                WorkFollowActiveDeActiveDate.Status = false;
                WorkFollowActiveDeActiveDate.EndDate = _now;
                WorkFollowActiveDeActiveDate.UpdateDateTime = _now;
                WorkFollowActiveDeActiveDate.UpdaterId = _userId;
            }

            clsWorkFollow WorkFollow = new clsWorkFollow()
            {
                WorkFollowTypeId = result.WorkFollowTypeId,
                InsertDateTime = _now,
                CreatorId = _userId
            };
            _context.WorkFollows.Add(WorkFollow);
            clsWorkFollowActiveDeActiveDate workFollowActiveDeActiveDate = new clsWorkFollowActiveDeActiveDate()
            {
                WorkFollowId = WorkFollow.ID,
                Status = true,
                StartDate = _now,
                CreatorId = _userId,
                InsertDateTime = _now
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
                        CreatorId = _userId,
                        InsertDateTime = _now
                    };
                    _context.WorkFollowLevels.Add(workFollowLevel);
                }
            }
            _context.SaveChanges();

            string strMessage = ConstantKeys.UpdateDoneSuccessfully; //"Update was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}