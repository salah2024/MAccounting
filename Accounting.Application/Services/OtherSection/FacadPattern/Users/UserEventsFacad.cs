using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.UserEvents.Commands.UpdateUserEventIsView;
using Accounting.Application.Interface.UserSection.UserEvents.Queries.GetUserEvents;
using Accounting.Application.Services.UserSection.UserEvents.Commands.UpdateUserEventIsView;
using Accounting.Application.Services.UserSection.UserEvents.Queries.GetUserEvents;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class UserEventsFacad : IUserEventsFacad
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserEventsFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private IGetUserEventsService _getUserEventsService;
    public IGetUserEventsService getUserEventsService
    {
        get
        {
            return _getUserEventsService = _getUserEventsService ?? new GetUserEventsService(_context, _httpContextAccessor);
        }
    }
    private IUpdateUserEventIsViewService _updateUserEventIsViewService;
    public IUpdateUserEventIsViewService updateUserEventIsViewService
    {
        get
        {
            return _updateUserEventIsViewService = _updateUserEventIsViewService ?? new UpdateUserEventIsViewService(_context, _httpContextAccessor);
        }
    }
}