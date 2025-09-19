using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Commands.DeleteTask;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Commands.DeleteTask;

public class DeleteTaskService: IDeleteTaskService
{
    private readonly IDataBaseContext _context;
    public DeleteTaskService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteTask(RequestDeleteTaskDto Request)
    {
        var CurrentTask = _context.Tasks.FirstOrDefault(x => x.ID == Request.TaskId);
        if (CurrentTask != null)
        {
            CurrentTask.IsDeleted = true;
            CurrentTask.RemoveDateTime= DateTime.Now;
            _context.SaveChanges();

            string strMessage = "Delete was successful";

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