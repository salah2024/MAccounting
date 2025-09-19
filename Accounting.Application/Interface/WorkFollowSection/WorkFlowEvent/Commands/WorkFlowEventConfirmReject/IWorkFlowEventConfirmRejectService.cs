using Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;

public interface IWorkFlowEventConfirmRejectService
{
    ResultDto WorkFlowEventConfirmReject(WorkFlowEventConfirmRejectDto reqFrm);
}