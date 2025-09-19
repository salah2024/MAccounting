using Accounting.Application.Services.UserSection.UserEvents.Queries.GetUserEvents;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserEvents.Queries.GetUserEvents;

public interface IGetUserEventsService
{
    ResultDto<List<WorkFollowEventStatesForUserEventsDto>> GetUserEvents(UserEventsDto frm);
}