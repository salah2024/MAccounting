using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoriesForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoriesForCombo;

public interface IGetAllCategoriesForComboService
{
    Task<ResultDto<ResultGetAllCategoriesForComboDto>> ExecuteAsync(RequestGetAllCategoriesForComboDto request);
}