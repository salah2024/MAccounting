using Accounting.Application.Interface.UserSection.Task.Commands.DeleteTask;
using Accounting.Application.Interface.UserSection.Task.Commands.InsertTask;
using Accounting.Application.Interface.UserSection.Task.Commands.UpdateTask;
using Accounting.Application.Interface.UserSection.Task.Commands.UpdateTaskParent;
using Accounting.Application.Interface.UserSection.Task.Queries.GetAllTasks;
using Accounting.Application.Interface.UserSection.Task.Queries.GetTaskWithId;
using Accounting.Application.Interface.UserSection.Task.Queries.ViewTaskDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface ITaskFacad
{
    IGetAllTasksService getAllTaskService { get; }
    IAddNewTaskService addNewTaskService { get; }
    IUpdateTaskService updateTaskService { get; }
    IDeleteTaskService deleteTaskService { get; }
    IGetTaskWithIdService getTaskWithIdService { get; }
    IViewTaskDetailsService viewTaskDetailsService { get; }
    IUpdateTaskParentService updateTaskParentService { get; }
        




}