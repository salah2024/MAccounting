using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Commands.UpdateTask;
using Accounting.Application.Services.UserSection.Task.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Commands.UpdateTask;

public class UpdateTaskService: IUpdateTaskService
{
    private readonly IDataBaseContext _context;
    public UpdateTaskService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateTask(UpdateTaskFrm Request)
    {
        var CurrentTask = _context.Tasks.FirstOrDefault(x => x.ID == Request.TaskId);
        if (CurrentTask != null)
        {
            CurrentTask.Name = Request.Name;
            CurrentTask.Description = Request.Description;
            CurrentTask.UpdateDateTime = DateTime.Now;
            _context.SaveChanges();

            string strMessage = "Update was successful";

            return new ResultDto
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }

}