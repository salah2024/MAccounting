using Accounting.Application.Services.UserSection.Task.Commands.DeleteTask;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Task.Commands.DeleteTask;

public interface IDeleteTaskService
{
    ResultDto DeleteTask(RequestDeleteTaskDto Request);
}