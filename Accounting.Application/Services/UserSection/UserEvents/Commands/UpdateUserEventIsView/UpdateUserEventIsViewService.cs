using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserEvents.Commands.UpdateUserEventIsView;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.WorkFollow;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.UserEvents.Commands.UpdateUserEventIsView;

public class UpdateUserEventIsViewService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IUpdateUserEventIsViewService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto UpdateUserEventIsView(WorkFollowEventStateDto Request)
    {
        clsWorkFollowEventState currentWorkFollowEventState = _context.WorkFollowEventStates.FirstOrDefault(x => x.ID == Request.WorkFlowEventStateId);
        if (currentWorkFollowEventState != null)
        {
            currentWorkFollowEventState.IsView = true;
            currentWorkFollowEventState.UserViewerId = gCurrentUserId;
        }
        _context.SaveChanges();

        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.UpdateDoneSuccessfully //"update was done correctly",
        };
    }
}