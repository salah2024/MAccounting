using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;

public interface IGetAllWithObjectNameService
{
    //ResultDto<ResultGetAllWithObjectNameDto> GetAllWithObjectName(RequestGetAllWithObjectNameDto request);
    ResultDto<Dictionary<string, object>> GetAllWithObjectName(RequestGetAllWithObjectNameDto request);
}