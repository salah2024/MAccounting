using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Commands.InsertTask;
using Accounting.Application.Services.UserSection.Task.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Commands.InsertTask;

public class AddNewTaskService: IAddNewTaskService
{
    private readonly IDataBaseContext _context;
    public AddNewTaskService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultAddNewTaskDto> AddNewTask(NewTaskFrm request)
    {
        clsTask Tasks = new clsTask()
        {
            ParentId= request.ParentId,
            Name = request.Name,
            Description = request.Description,
        };
        _context.Tasks.Add(Tasks);
        _context.SaveChanges();

        string strMessage = "insert was done correctly";

        return new ResultDto<ResultAddNewTaskDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultAddNewTaskDto
            {
                TaskId = Tasks.ID,
            }
        };
    }
}