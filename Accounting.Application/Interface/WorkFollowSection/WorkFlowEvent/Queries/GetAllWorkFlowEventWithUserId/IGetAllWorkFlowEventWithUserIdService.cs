using Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Queries.GetAllWorkFlowEventWithUserId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Queries.GetAllWorkFlowEventWithUserId;

public interface IGetAllWorkFlowEventWithUserIdService
{
    ResultDto<List<ResultGetAllWorkFlowWithUserIdDto>> GetAllWorkFlowEventWithUserId();
}