using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.InsertTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Commands.UpdateTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;
using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;
using Accounting.Application.Services.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Commands.InsertTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Commands.UpdateTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;
using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class TaskTranslateFacad: ITaskTranslateFacad
{
    private IDataBaseContext _context;

    public TaskTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertTaskTranslateService _insertTaskTranslateService;

    public IInsertTaskTranslateService insertTaskTranslateService
    {
        get
        {
            return _insertTaskTranslateService =
                _insertTaskTranslateService ?? new InsertTaskTranslateService(_context);
        }
    }


    private IUpdateTaskTranslateService _updateTaskTranslateService;

    public IUpdateTaskTranslateService updateTaskTranslateService
    {
        get
        {
            return _updateTaskTranslateService =
                _updateTaskTranslateService ?? new UpdateTaskTranslateService(_context);
        }
    }


    private IDeleteTaskTranslateService _deleteTaskTranslateService;

    public IDeleteTaskTranslateService deleteTaskTranslateService
    {
        get
        {
            return _deleteTaskTranslateService =
                _deleteTaskTranslateService ?? new DeleteTaskTranslateService(_context);
        }
    }


    private IGetAllLanguageForTaskTranslateService _getAllLanguageForTaskTranslate;

    public IGetAllLanguageForTaskTranslateService getAllLanguageForTaskTranslate
    {
        get
        {
            return _getAllLanguageForTaskTranslate = _getAllLanguageForTaskTranslate ??
                                                     new GetAllLanguageForTaskTranslateService(_context);
        }
    }


    private IGetAllTaskTranslateService _getAllTaskTranslateService;

    public IGetAllTaskTranslateService getAllTaskTranslateService
    {
        get
        {
            return _getAllTaskTranslateService =
                _getAllTaskTranslateService ?? new GetAllTaskTranslateService(_context);
        }
    }


    private IGetTaskTranslateWithIdService _getTaskTranslateWithIdService;

    public IGetTaskTranslateWithIdService getTaskTranslateWithIdService
    {
        get
        {
            return _getTaskTranslateWithIdService =
                _getTaskTranslateWithIdService ?? new GetTaskTranslateWithIdService(_context);
        }
    }
}