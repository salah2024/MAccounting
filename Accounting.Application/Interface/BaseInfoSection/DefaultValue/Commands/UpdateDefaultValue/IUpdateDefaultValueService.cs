using Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.UpdateDefaultValue;

public interface IUpdateDefaultValueService
{
    ResultDto UpdateDefaultValue(UpdateDefaultValueFrm reqFrm);
}