using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.UserSection.Task.Commands.UpdateTaskParent;

public class CheckValidParentIdForUpdateTask
{
    private readonly IDataBaseContext _context;

    public CheckValidParentIdForUpdateTask(IDataBaseContext context)
    {
        _context = context;
    }
    public bool CheckIsParentInChildren(RequestCheckValidParentIdForUpdateTask request)
    {
        bool blnCheck = false;
        var lst = _context.Tasks.Where(x => x.ParentId == request.TaskId).ToList();
        foreach (var item in lst)
        {
            if (item.ID == request.ParentId)
            {
                blnCheck = true;
                break;
            }
            else
            {
                RequestCheckValidParentIdForUpdateTask newReq = new RequestCheckValidParentIdForUpdateTask()
                {
                    TaskId = item.ID,
                    ParentId = request.ParentId,
                };
                blnCheck = CheckIsParentInChildren(newReq);
            }
        }
        return blnCheck;
    }
}