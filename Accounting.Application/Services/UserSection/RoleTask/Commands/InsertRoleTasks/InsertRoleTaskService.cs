using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTask.Commands.InsertRoleTasks;
using Accounting.Application.Services.UserSection.RoleTask.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;
using Accounting.Domain.Entities.ToolsOnForm;

namespace Accounting.Application.Services.UserSection.RoleTask.Commands.InsertRoleTasks;

public class InsertRoleTaskService : IInsertRoleTaskService
{
    private readonly IDataBaseContext _context;
    public InsertRoleTaskService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto InserRoleTask(NewRoleTaskFrm request)
    {
            var roleTask = _context.RoleTasks
                .Where(z => z.RoleId == request.RoleId && z.IsDeleted == false).ToList();
            foreach (var item in roleTask)
            {
                var lstRoleTaskFunctionsRelated = _context.RoleTaskFunctionsRelatedToTasks.Where(r => r.RoleTaskId == item.ID).ToList();
                var lstRoleTaskDate = _context.RoleTaskDates.Where(r => r.RoleTaskId == item.ID).ToList();
                    
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;

                foreach (var dateSub in lstRoleTaskDate)
                {
                    dateSub.IsDeleted = true;
                    dateSub.RemoveDateTime = DateTime.Now;
                }

                foreach (var subItem in lstRoleTaskFunctionsRelated)
                {
                    var lstRoleTaskFunctionsRelatedToTaskDate = _context.RoleTaskFunctionsRelatedToTaskDates.Where(r => r.RoleTaskFunctionsRelatedToTaskId == subItem.ID).ToList();
                    subItem.IsDeleted = true;
                    subItem.RemoveDateTime = DateTime.Now;

                    foreach (var dateSubItem in lstRoleTaskFunctionsRelatedToTaskDate)
                    {
                        dateSubItem.IsDeleted = true;
                        dateSubItem.RemoveDateTime = DateTime.Now;
                    }
                }
            }
            var roleTaskDate = _context.RoleTaskDates.Include(z => z.RoleTask)
                .Where(z => z.RoleTask.RoleId == request.RoleId).ToList();
            foreach (var item in roleTaskDate)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
            }

            foreach (var item in request.lstTasksAndDates)
            {
                Guid roleTaskId = Guid.NewGuid();
                clsRoleTask newRoleTask = new clsRoleTask()
                {
                    ID = roleTaskId,
                    TaskId = item.TaskId,
                    RoleId = request.RoleId,
                };
                _context.RoleTasks.Add(newRoleTask);

                PersianCalendar pc = new PersianCalendar();
                DateTime DtFromDate = new DateTime();
                if (item.FromDate != "")
                {
                    string[] ShamsiDateFromDate = item.FromDate.Split('/');
                    int YearFromDate = int.Parse(ShamsiDateFromDate[0]);
                    int MonthFromDate = int.Parse(ShamsiDateFromDate[1]);
                    int DayFromDate = int.Parse(ShamsiDateFromDate[2]);
                    DateTime DtTemp = new DateTime(YearFromDate, MonthFromDate, DayFromDate, pc);
                    DtFromDate = new DateTime(DtTemp.Year, DtTemp.Month, DtTemp.Day);
                }

                DateTime DtToDate = new DateTime();
                if (item.ToDate != "")
                {
                    string[] ShamsiDateToDate = item.ToDate.Split('/');
                    int YearToDate = int.Parse(ShamsiDateToDate[0]);
                    int MonthToDate = int.Parse(ShamsiDateToDate[1]);
                    int DayToDate = int.Parse(ShamsiDateToDate[2]);
                    DtToDate = new DateTime(YearToDate, MonthToDate, DayToDate, pc);
                }

                clsRoleTaskDate newRoleTaskDate = new clsRoleTaskDate()
                {
                    RoleTaskId = newRoleTask.ID,
                    DaysNum = item.DaysNum,
                    FromDate = DtFromDate,
                    ToDate = DtToDate,
                };
                _context.RoleTaskDates.Add(newRoleTaskDate);

                foreach (var roleTaskFunctionRelatedToTask in request.lstRoleTaskFunctionsRelatedToTaskAndDates)
                {
                    clsRoleTaskFunctionsRelatedToTask RoleTaskFunctionsRelatedToTaskTask = new clsRoleTaskFunctionsRelatedToTask()
                    {
                        FunctionsRelatedToTaskId = roleTaskFunctionRelatedToTask.FunctionRelatedToTaskId,
                        RoleTaskId = roleTaskId
                    };

                }
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";

            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage,
            };
       
    }
}