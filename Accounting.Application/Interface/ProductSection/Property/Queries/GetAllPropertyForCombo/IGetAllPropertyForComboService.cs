using Accounting.Application.Services.ProductSection.Property.Queries.GetAllProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyForCombo;

public interface IGetAllPropertyForComboService
{
    ResultDto<List<ResultGetAllPropertyForComboDto>> GetAllPropertyForCombo(RequestGetAllPropertyForComboDto request);
}