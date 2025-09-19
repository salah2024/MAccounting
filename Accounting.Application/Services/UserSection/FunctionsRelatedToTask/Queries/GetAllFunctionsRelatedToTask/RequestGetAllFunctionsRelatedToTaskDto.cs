using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;

public class RequestGetAllFunctionsRelatedToTaskDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}