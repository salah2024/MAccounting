using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.WorkFollow;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Common.WorkFlowEvents;

public class WorkFlowEventInsertService
{
    public void InsertWorkFlowEvent(IDataBaseContext _context, string WorkFollowTypeName, Guid RecordId, clsUserInfo currentUser)
    {
        clsWorkFollow WorkFollow = _context.WorkFollows.Include(x => x.WorkFollowActiveDeActiveDates)
            .Include(x => x.WorkFollowLevels)
            .Where(x => x.WorkFollowType.Name.ToLower() == WorkFollowTypeName
                        && x.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).FirstOrDefault().Status == true
            ).FirstOrDefault();

        if (WorkFollow != null)
        {
            List<clsWorkFollowLevel> lstWorkFollowLevels =
                _context.WorkFollowLevels.Where(x => x.WorkFollowId == WorkFollow.ID).OrderBy(x => x.Order).ToList();
            if (lstWorkFollowLevels.Count != 0)
            {
                clsWorkFollowEvent workFollowEvent = new clsWorkFollowEvent
                {
                    WorkFollowId = WorkFollow.ID,
                    RecordId = RecordId,
                    CreatorId = currentUser.Id
                };
                _context.WorkFollowEvents.Add(workFollowEvent);

                clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                {
                    Title = "New " + WorkFollowTypeName,
                    Description = " new " + WorkFollowTypeName + " was registered by " + currentUser.FirstName + " " + currentUser.LastName,
                    ////یک حواله انبار (فاکتور خرید) یا فاکتور فروش جدید توسط ... ثبت گردید
                    Confirm = null,
                    IsView = false,
                    WorkFollowEventId = workFollowEvent.ID,
                    WorkFollowLevelNum = lstWorkFollowLevels.FirstOrDefault().Order,
                    UserConfirmRejectId = null,
                    UserViewer = null,
                    CreatorId = currentUser.Id
                };
                _context.WorkFollowEventStates.Add(workFollowEventState);
            }
        }
    }
}