using Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;

public interface IWorkFlowEventWithOutIdeaService
{
    ResultDto WorkFlowEventWithOutIdea(WorkFlowEventWithOutIdeaDto Request, ResultGetTokenDto resultGetTokenDto);
}