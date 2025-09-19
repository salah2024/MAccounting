using Accounting.Application.Services.UserSection.Task.Commands.InsertTask;
using Accounting.Application.Services.UserSection.Task.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Commands.InsertTask;

public interface IAddNewTaskService
{
    ResultDto<ResultAddNewTaskDto> AddNewTask(NewTaskFrm request);
}