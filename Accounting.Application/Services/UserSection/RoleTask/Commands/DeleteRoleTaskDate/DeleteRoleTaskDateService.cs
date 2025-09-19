using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTask.Commands.DeleteRoleTaskDate;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.RoleTask.Commands.DeleteRoleTaskDate;

public class DeleteRoleTaskDateService: IDeleteRoleTaskDateService
{
    private readonly IDataBaseContext _context;

    public DeleteRoleTaskDateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteRoleTaskDate(RequestDeleteRoleTaskDateDto request)
    {
        var RoleTaskDate = _context.RoleTaskDates
            .Where(x => x.RoleTaskId == request.RoleTaskId).FirstOrDefault();
        if (RoleTaskDate != null)
        {
            RoleTaskDate.IsDeleted = true;
            RoleTaskDate.RemoveDateTime = DateTime.Now;
        }
        _context.SaveChanges();

        string strMessage = "Delete was successful";

        return new ResultDto
        {
            IsSuccess = true,
            Message = strMessage
        };
    }
}