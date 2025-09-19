using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Commands.DeleteTask;
using Accounting.Application.Interface.UserSection.Task.Commands.InsertTask;
using Accounting.Application.Interface.UserSection.Task.Commands.UpdateTask;
using Accounting.Application.Interface.UserSection.Task.Queries.GetAllTasks;
using Accounting.Application.Interface.UserSection.Task.Queries.GetTaskWithId;
using Accounting.Application.Interface.UserSection.Task.Queries.ViewTaskDetails;
using Accounting.Application.Services.UserSection.Task.Queries.ViewTaskDetails;
using Accounting.Application.Services.UserSection.Task.Commands.DeleteTask;
using Accounting.Application.Services.UserSection.Task.Commands.InsertTask;
using Accounting.Application.Services.UserSection.Task.Commands.UpdateTask;
using Accounting.Application.Services.UserSection.Task.Queries.GetAllTasks;
using Accounting.Application.Services.UserSection.Task.Queries.GetTaskWithId;
using Accounting.Application.Interface.UserSection.Task.Commands.UpdateTaskParent;
using Accounting.Application.Services.UserSection.Task.Commands.UpdateTaskParent;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class TaskFacad : ITaskFacad
{
    private readonly IDataBaseContext _context;
    public TaskFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllTasksService _getAllTasksService;
    public IGetAllTasksService getAllTaskService
    {
        get
        {
            return _getAllTasksService = _getAllTasksService ?? new GetAllTasksService(_context);
        }
    }

    private IAddNewTaskService _addNewTaskService;
    public IAddNewTaskService addNewTaskService
    {
        get
        {
            return _addNewTaskService = _addNewTaskService ?? new AddNewTaskService(_context);
        }
    }

    private IUpdateTaskService _updateTaskService;
    public IUpdateTaskService updateTaskService
    {
        get
        {
            return _updateTaskService = _updateTaskService ?? new UpdateTaskService(_context);
        }
    }

    private IDeleteTaskService _deleteTaskService;
    public IDeleteTaskService deleteTaskService
    {
        get
        {
            return _deleteTaskService = _deleteTaskService ?? new DeleteTaskService(_context);
        }
    }

    private IGetTaskWithIdService _getTaskWithIdService;
    public IGetTaskWithIdService getTaskWithIdService
    {
        get
        {
            return _getTaskWithIdService = _getTaskWithIdService ?? new GetTaskWithIdService(_context);
        }
    }

    private IViewTaskDetailsService _viewTaskDetailsService;
    public IViewTaskDetailsService viewTaskDetailsService
    {
        get
        {
            return _viewTaskDetailsService = _viewTaskDetailsService ?? new ViewTaskDetailsService(_context);
        }
    }

    private IUpdateTaskParentService _updateTaskParentService;
    public IUpdateTaskParentService updateTaskParentService
    {
        get
        {
            return _updateTaskParentService = _updateTaskParentService ?? new UpdateTaskParentService(_context);
        }
    }

        
}