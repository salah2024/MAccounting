using Accounting.Application.Services.UserSection.Task.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Commands.UpdateTask;

public interface IUpdateTaskService
{
    ResultDto UpdateTask(UpdateTaskFrm Request);
}