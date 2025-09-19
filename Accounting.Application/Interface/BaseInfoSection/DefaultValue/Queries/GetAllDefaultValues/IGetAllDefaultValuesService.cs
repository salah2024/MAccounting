using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;

public interface IGetAllDefaultValuesService
{
    ResultDto<List<ResultGetAllDefaultValueDto>> GetAllDefaultValue(RequestGetAllDefaultValueDto Request);
}