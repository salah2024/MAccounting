using Accounting.Application.Services.UserSection.Visitor.Commands.ChangeStatusLoginApp;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.ChangeStatusLoginApp;

public interface IChangeStatusLoginAppService
{
    ResultDto ChangeStatusLoginApp(RequestChangeStatusLoginAppDto request);
}