using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureForFunctionRelated;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureTypeForFunctionRelated;



public interface IGetAllNatureTypeForFunctionRelatedService
{
    ResultDto<List<ResultGetAllNatureTypeForFunctionRelatedDto>> GetAllNatureTypeForFunctionRelated();
}