using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetTasksForCheckBox;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.RoleTask.Queries.GetTasksForCheckBox;

public class GetTasksForCheckBoxService: IGetTasksForCheckBoxService
{
    private readonly IDataBaseContext _context;
    public GetTasksForCheckBoxService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultAllTasksForCheckBoxDto>> GetTasksForCheckBox()
    {
        var AllTasksQry = _context.Tasks.Select(p => new ResultAllTasksForCheckBoxDto()
        {
            Id = p.ID,
            ParentId = p.ParentId,
            Name = p.Name,
            Description = p.Description,
        });
        if (AllTasksQry != null)
        {
            string strMessage = "The list was returned correctly";

            List<ResultAllTasksForCheckBoxDto> lstResultAllTasks = AllTasksQry.ToList();
            return new ResultDto<List<ResultAllTasksForCheckBoxDto>>()
            {
                Data = lstResultAllTasks,
                Message = strMessage,
                IsSuccess = true,
            };
        }
        else
        {
            string strMessage = "The list was not returned correctly";

            return new ResultDto<List<ResultAllTasksForCheckBoxDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultAllTasksForCheckBoxDto>(),
            };
        }
    }
}