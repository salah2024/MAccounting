using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;

public interface IGetAllBaseInfoForComboService
{
    ResultDto<List<ResultGetAllBaseInfoForComboDto>> GetAllBaseInfoForCombo(RequestGetAllBaseInfoForComboDto Request, ResultGetTokenDto resultGetTokenDto);
}