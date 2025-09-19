using Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaForCombo;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaForCombo;

public interface IGetAllAreaForComboService
{
    public ResultDto<List<ResultGetAllAreaForComboDto>> GetAllAreaForCombo(RequestGetAllAreaForComboDto Request, ResultGetTokenDto resultGetTokenDto);
}