using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;



public interface IGetAllToolsOnFormForFunctionRelatedService
{
    ResultDto<List<ResultGetAllToolsOnFormForFunctionRelatedDto>> GetAllToolsOnFormForFunctionRelated();
}