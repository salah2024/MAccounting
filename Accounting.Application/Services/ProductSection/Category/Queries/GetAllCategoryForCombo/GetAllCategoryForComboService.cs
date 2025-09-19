using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoryForCombo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryForCombo;
public class GetAllCategoryForComboService: IGetAllCategoryForComboService
{
    private IDataBaseContext _context;

    public GetAllCategoryForComboService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllCategoryForComboDto>> GetAllCategoryForCombo()
    {
        var ressult = _context.Categories.Select(item => new ResultGetAllCategoryForComboDto()
        {
            CategoryId = item.ID,
            CategoryName = item.Name
        }).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllCategoryForComboDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = ressult
        };
    }
}
