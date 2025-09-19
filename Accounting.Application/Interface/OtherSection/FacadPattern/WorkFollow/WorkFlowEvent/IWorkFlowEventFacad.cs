using Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;
using Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Queries.GetAllWorkFlowEventWithUserId;
using Accounting.Application.Interface.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFlowEvent;

public interface IWorkFlowEventFacad
{
    IGetAllWorkFlowEventWithUserIdService getAllWorkFlowEventWithUserIdService { get; }
    IWorkFlowEventWithOutIdeaService workFlowEventWithOutIdeaService { get; }
    IWorkFlowEventConfirmRejectService workFlowEventConfirmRejectService { get; }
}