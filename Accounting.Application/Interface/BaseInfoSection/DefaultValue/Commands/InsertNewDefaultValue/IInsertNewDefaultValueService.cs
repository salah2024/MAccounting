using Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;

public interface IInsertNewDefaultValueService
{
    ResultDto<ResultInsertNewDefaultValueDto> InsertNewDefaultValue(NewDefaultValueFrm reqFrm);
}