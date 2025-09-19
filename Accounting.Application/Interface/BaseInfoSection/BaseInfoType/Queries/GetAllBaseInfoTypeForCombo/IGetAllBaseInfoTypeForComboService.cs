using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;

public interface IGetAllBaseInfoTypeForComboService
{
    ResultDto<List<ResultGetAllBaseInfoTypeForComboDto>> GetAllBaseInfoTypeForCombo();
}