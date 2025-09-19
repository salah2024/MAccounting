using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserEvents.Queries.GetUserEvents;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.UserEvents.Queries.GetUserEvents;

public class GetUserEventsService : IGetUserEventsService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetUserEventsService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<List<WorkFollowEventStatesForUserEventsDto>> GetUserEvents(UserEventsDto frm)
    {
        int rowsCount = 0;
        Guid gCurrentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();//frm.UserId != null ? frm.UserId.Value : 
        List<Guid> lstRoleIds = _context.UserInRoles.Where(x => x.UserId == gCurrentUserId).Select(x => x.RoleId).ToList();
        var getAllWorkFlowLevelWithUserId = _context.WorkFollowLevels.OrderBy(x => x.Order).Select(x => new WorkFlowLevelWithUserForGetUserEventsDto
        {
            LevelNum = x.Order,
            Status = x.WorkFollow.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).FirstOrDefault().Status,
            WorkFlowId = x.WorkFollowId,
            UserId = x.UserReceiverId != null ? x.UserReceiverId.Value : Guid.NewGuid(),
            ReceiverType = x.ReceiverType,
        }).Where(x => x.UserId == gCurrentUserId && x.ReceiverType == 2 && x.Status == true).ToList();

        var getAllWorkFlowLevelWithRoleId = _context.WorkFollowLevels.OrderBy(x => x.Order).Select(x => new WorkFlowLevelWithUserForGetUserEventsDto
        {
            LevelNum = x.Order,
            Status = x.WorkFollow.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).FirstOrDefault().Status,
            WorkFlowId = x.WorkFollowId,
            RoleId = x.RoleReceiverId != null ? x.RoleReceiverId.Value : Guid.NewGuid(),
            ReceiverType = x.ReceiverType,
        }).Where(x => lstRoleIds.Contains(x.RoleId) && x.ReceiverType == 1 && x.Status == true).ToList();

        List<WorkFollowEventStatesForUserEventsDto> lstWorkFollowEventStates = _context.WorkFollowEventStates.Include(x => x.WorkFollowEvent)
            .Where(x => ((getAllWorkFlowLevelWithUserId.Select(x => x.WorkFlowId).Contains(x.WorkFollowEvent.WorkFollowId) && getAllWorkFlowLevelWithUserId.Select(x => x.LevelNum).Contains(x.WorkFollowLevelNum)) ||
                         (getAllWorkFlowLevelWithRoleId.Select(x => x.WorkFlowId).Contains(x.WorkFollowEvent.WorkFollowId) && getAllWorkFlowLevelWithRoleId.Select(x => x.LevelNum).Contains(x.WorkFollowLevelNum)))
                        && ((x.Confirm == null && x.IsView == false) || (x.Confirm == null && x.IsView == true && x.UserViewerId == gCurrentUserId)))
            .Select(item => new WorkFollowEventStatesForUserEventsDto
            {
                Title = item.Title,
                Description = item.Description,
                WorkFlowTypeName = item.WorkFollowEvent.WorkFollow.WorkFollowType.Name,
                WorkFlowLevelNum = item.WorkFollowLevelNum,
                RecordId = item.WorkFollowEvent.RecordId,
                WorkFlowId = item.WorkFollowEvent.WorkFollowId,
                WorkFlowEventStateId = item.ID,
                InsertDateTime = item.InsertDateTime,
            }).ToPaged(frm.Page, frm.PageSize, out rowsCount).ToList();

        return new ResultDto<List<WorkFollowEventStatesForUserEventsDto>>()
        {
            Message = "the list was return successfully",
            IsSuccess = true,
            Data = lstWorkFollowEventStates,
            ListCount = rowsCount,
        };
    }
}

public class UserEventsDto
{
    //public Guid? UserId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    //public Guid? RoleId { get; set; }
}