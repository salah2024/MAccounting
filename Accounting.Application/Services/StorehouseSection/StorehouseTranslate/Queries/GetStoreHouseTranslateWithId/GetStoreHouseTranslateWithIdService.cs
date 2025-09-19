using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;

public class GetStoreHouseTranslateWithIdService: IGetStoreHouseTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetStoreHouseTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetStoreHouseTranslateWithIdDto> GetStoreHouseTranslateWithId(RequestGetStoreHouseTranslateWithIdDto reqFrm)
    {
        ResultGetStoreHouseTranslateWithIdDto getStoreHouseTranslate = _context.StorehouseTranslates
            .Where(s => s.ID == reqFrm.StoreHouseTranslateId)
            .Select(item => new ResultGetStoreHouseTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetStoreHouseTranslateWithIdDto>()
        {
            Data = getStoreHouseTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}