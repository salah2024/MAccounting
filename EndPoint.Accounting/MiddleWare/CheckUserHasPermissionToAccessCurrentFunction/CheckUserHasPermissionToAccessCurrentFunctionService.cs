using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common;
using Accounting.Common.Dto;

namespace Accounting.MiddleWare.CheckUserHasPermissionToAccessCurrentFunction;

public class CheckUserHasPermissionToAccessCurrentFunctionService
{
    private readonly IDataBaseContext _context;
    public CheckUserHasPermissionToAccessCurrentFunctionService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto CheckUserHasPermissionToAccessCurrentFunction(RequestUserFunctionDto request)
    {
        var Permisstionlist = (from role in _context.Roles
            join
                userInRole in _context.UserInRoles on role.Id equals userInRole.RoleId
            join
                roleTask in _context.RoleTasks on role.Id equals roleTask.RoleId
            join
                task in _context.Tasks on roleTask.TaskId equals task.ID
            join
                functionsRelatedToTask in _context.FunctionsRelatedToTasks on task.ID equals functionsRelatedToTask.TaskId
            where (userInRole.UserId==request.UserId && functionsRelatedToTask.FunctionName==request.FunctionName
                                                     && functionsRelatedToTask.IsDeleted==false)
            select new
            {
                TaskName = task.Name,
                RoleName = role.Name,
                functionsRelatedToTaskName = functionsRelatedToTask.FunctionName,
                DaysNum = _context.RoleTaskDates.Where(x => x.IsDeleted == false && x.RoleTaskId == roleTask.ID).FirstOrDefault().DaysNum,
                FromDate = _context.RoleTaskDates.Where(x => x.IsDeleted == false && x.RoleTaskId == roleTask.ID).FirstOrDefault().FromDate.ToString(),
                ToDate = _context.RoleTaskDates.Where(x => x.IsDeleted == false && x.RoleTaskId == roleTask.ID).FirstOrDefault().ToDate.ToString(),
            }).FirstOrDefault();
        bool blnCheck = true;
        if (Permisstionlist != null)
        {
            if (Permisstionlist.FromDate != null)
            {
                DateTime currentDateTime = DateTime.Now.Date;
                DateTime dateTimeFrom = DateTime.Parse(Permisstionlist.FromDate.Substring(0,10));
                if (Permisstionlist.ToDate != null)
                {
                    DateTime dateTimeTo = DateTime.Parse(Permisstionlist.ToDate.Substring(0, 10));
                    if (currentDateTime < dateTimeTo && currentDateTime > dateTimeFrom)
                    {
                        if (Permisstionlist.DaysNum != null)
                        {
                            string[] DaysNumSplit = Permisstionlist.DaysNum.Split(',');
                            int currentDaysNumSolar = SolarDate.CurrentDayNum;
                            if (DaysNumSplit.Contains(currentDaysNumSolar.ToString()))
                            {
                                blnCheck = true;
                            }
                            else
                                blnCheck = false;
                        }
                        else
                            blnCheck = true;
                    }
                    else
                        blnCheck = false;
                }
                else
                {
                    if (currentDateTime > dateTimeFrom)
                    {
                        if (Permisstionlist.DaysNum != null)
                        {
                            string[] DaysNumSplit = Permisstionlist.DaysNum.Split(',');
                            int currentDaysNumSolar = SolarDate.CurrentDayNum;
                            if (DaysNumSplit.Contains(currentDaysNumSolar.ToString()))
                            {
                                blnCheck = true;
                            }
                            else
                                blnCheck = false;
                        }
                        else
                            blnCheck = true;
                    }
                    else
                        blnCheck= false;
                }
            }
            else if (Permisstionlist.DaysNum != null)
            {
                string[] DaysNumSplit = Permisstionlist.DaysNum.Split(',');
                int currentDaysNumSolar = SolarDate.CurrentDayNum;
                if (DaysNumSplit.Contains(currentDaysNumSolar.ToString()))
                {
                    blnCheck = true;
                }
                else
                    blnCheck = false;
            }
        }
        else
            blnCheck = false;

        return new ResultDto
        {
            IsSuccess = blnCheck,
            Message = ""
        };
    }
}