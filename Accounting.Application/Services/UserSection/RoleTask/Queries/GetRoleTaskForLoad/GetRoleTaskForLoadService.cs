using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRoleTaskForLoad;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.RoleTask.Queries.GetRoleTaskForLoad;

public class GetRoleTaskForLoadService: IGetRoleTaskForLoadService
{
    private readonly IDataBaseContext _context;
    public GetRoleTaskForLoadService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultAllRoleTasksForLoadDto>> GetRoleTaskForLoad(RequestAllRoleTasksForLoadDto request)
    {
        var qryAllRoleTask = _context.RoleTasks
            .Where(x => x.RoleId == request.RoleId)
            .Select(p => new ResultAllRoleTasksForLoadDto()
            {
                TaskId = p.TaskId,
                resultAllRoleTasksDateForLoadDto = (from roleTaskDate in _context.RoleTaskDates
                    where roleTaskDate.RoleTaskId==p.ID
                    select new ResultAllRoleTasksDateForLoadDto
                    {
                        DaysNum=roleTaskDate.DaysNum,
                        FromDate=roleTaskDate.FromDate,
                        ToDate=roleTaskDate.ToDate,
                        RoleTaskId=roleTaskDate.ID,
                        IsDeleted=roleTaskDate.IsDeleted
                    }).FirstOrDefault(),
            }).AsQueryable();
        List<ResultAllRoleTasksForLoadDto> lstAllRoleTasks = new List<ResultAllRoleTasksForLoadDto>();
        if (qryAllRoleTask != null)
        {
            lstAllRoleTasks = qryAllRoleTask.ToList();
        }

        string strMessage = "The list was returned correctly";

        return new ResultDto<List<ResultAllRoleTasksForLoadDto>>()
        {
            Data = lstAllRoleTasks,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}