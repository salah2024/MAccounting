using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoryForCombo;
public interface IGetAllCategoryForComboService
{
    ResultDto<List<ResultGetAllCategoryForComboDto>> GetAllCategoryForCombo();
}
