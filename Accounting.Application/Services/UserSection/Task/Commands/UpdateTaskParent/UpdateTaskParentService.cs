using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Commands.UpdateTaskParent;
using Accounting.Application.Services.UserSection.Task.Commands.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Commands.UpdateTaskParent;

public class UpdateTaskParentService: IUpdateTaskParentService
{
    private IDataBaseContext _context;
    public UpdateTaskParentService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateTaskParent(UpdateTaskParentFrm reqFrm)
    {
        RequestCheckValidParentIdForUpdateTask request = new RequestCheckValidParentIdForUpdateTask()
        {
            TaskId = reqFrm.TaskId,
            ParentId = reqFrm.ParentId,
        };
        CheckValidParentIdForUpdateTask checkValidParentIdForUpdate = new CheckValidParentIdForUpdateTask(_context);
        bool check = checkValidParentIdForUpdate.CheckIsParentInChildren(request);
        if (!check)
        {
            var result = _context.Tasks.FirstOrDefault(c => c.ID == reqFrm.TaskId);
            if (result != null)
            {
                result.ParentId = reqFrm.ParentId;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        else
        {
            string strMessage = "It is not possible to move, the sent parent is one of the children of the item";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage// "امکان جابجایی وجود ندارد، والد ارسالی جزو فرزندان آیتم میباشد"
            };
        }
    }
}