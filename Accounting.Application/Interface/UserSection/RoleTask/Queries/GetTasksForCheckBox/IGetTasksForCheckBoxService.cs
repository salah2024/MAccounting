using Accounting.Application.Services.UserSection.RoleTask.Queries.GetTasksForCheckBox;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleTask.Queries.GetTasksForCheckBox;

public interface IGetTasksForCheckBoxService
{
    public ResultDto<List<ResultAllTasksForCheckBoxDto>> GetTasksForCheckBox();

}