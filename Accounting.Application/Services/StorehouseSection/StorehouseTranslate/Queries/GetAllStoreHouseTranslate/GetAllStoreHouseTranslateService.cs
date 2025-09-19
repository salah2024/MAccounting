using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;

public class GetAllStoreHouseTranslateService: IGetAllStoreHouseTranslateService
{
    private IDataBaseContext _context;

    public GetAllStoreHouseTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllStoreHouseTranslateDto>> GetAllStoreHouseTranslate(RequestGetAllStoreHouseTranslateDto reqFrm)
    {
        List<ResultGetAllStoreHouseTranslateDto> lstAllStoreHouseTranslate = _context.StorehouseTranslates
            .Where(s => s.StorehouseId == reqFrm.StoreHouseId)
            .Select(item => new ResultGetAllStoreHouseTranslateDto()
            {
                Id = item.ID,
                Name = item.Name,
                Description = item.Description,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllStoreHouseTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstAllStoreHouseTranslate,
            ListCount = lstAllStoreHouseTranslate.Count
        };
    }
}