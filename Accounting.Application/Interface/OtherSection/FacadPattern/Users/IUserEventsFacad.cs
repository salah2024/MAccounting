using Accounting.Application.Interface.UserSection.UserEvents.Commands.UpdateUserEventIsView;
using Accounting.Application.Interface.UserSection.UserEvents.Queries.GetUserEvents;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IUserEventsFacad
{
    IGetUserEventsService getUserEventsService { get; }
    IUpdateUserEventIsViewService updateUserEventIsViewService { get; }
}