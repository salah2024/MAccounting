using Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;

public interface IDeleteDefaultValueService
{
    ResultDto DeleteDefaultValue(RequestDeleteDefaultValueDto request);
}