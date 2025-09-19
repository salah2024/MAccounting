using Accounting.Application.Services.UserSection.UserEvents.Commands.UpdateUserEventIsView;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserEvents.Commands.UpdateUserEventIsView;

public interface IUpdateUserEventIsViewService
{
    ResultDto UpdateUserEventIsView(WorkFollowEventStateDto Request);
}