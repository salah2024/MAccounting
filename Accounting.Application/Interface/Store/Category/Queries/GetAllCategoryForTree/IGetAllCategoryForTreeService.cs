using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Category.Queries.GetAllCategoryForTree;

public interface IGetAllCategoryForTreeService
{
    ResultDto<List<ResultGetAllCategoryForTreeDto>> GetAllCategoryForTree(AllCategoryForTreeDto Request);
}