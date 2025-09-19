using Accounting.Application.Services.UserSection.Task.Commands.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Commands.UpdateTaskParent;

public interface IUpdateTaskParentService
{
    ResultDto UpdateTaskParent(UpdateTaskParentFrm reqFrm);
}