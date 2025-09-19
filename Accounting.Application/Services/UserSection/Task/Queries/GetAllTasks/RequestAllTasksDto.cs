using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.Task.Queries.GetAllTasks;

public class RequestAllTasksDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}