using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.WorkFollow;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;

public class WorkFlowEventWithOutIdeaService : IWorkFlowEventWithOutIdeaService
{
    private IDataBaseContext _context;
    public WorkFlowEventWithOutIdeaService(IDataBaseContext context)
    {
            _context = context;
        }

    public ResultDto WorkFlowEventWithOutIdea(WorkFlowEventWithOutIdeaDto Request, ResultGetTokenDto resultGetTokenDto)
    {
            Guid gCurrentUserId = Request.UserId; //Guid.Parse(resultGetTokenDto.UserId);
            clsUserInfo currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();
            clsWorkFollowEventState currentWorkFollowEventState = _context.WorkFollowEventStates.FirstOrDefault(x => x.ID == Request.WorkFlowEventStateId);
            currentWorkFollowEventState.IsView = null;
            clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
            {
                IsView = false,
                Confirm = null,
                CreatorId = gCurrentUserId,
                Description = currentWorkFollowEventState.Description + " - Without idea - " + currentUser.FirstName + " " + currentUser.LastName + " - " + Request.Description,
                WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum,
                Title = currentWorkFollowEventState.Title,
                WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
            };
            _context.WorkFollowEventStates.Add(workFollowEventState);
            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = "insert without idea was done correctly"
            };
        }
}