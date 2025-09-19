using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllUnitsForInsertProductModelOffGift;

public class StoreGetAllUnitsForInsertProductModelOffGiftService: IStoreGetAllUnitsForInsertProductModelOffGiftService
{
    private readonly IDataBaseContext _context;
    public StoreGetAllUnitsForInsertProductModelOffGiftService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultUnitsForInsertProductModelOffGiftsDto>> GetUnitsForInsertProductModelOffGift(RequestUnitsForInsertProductModelOffGiftsDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        var UnitsForPMSHReceiptValues =
            _context.ProductModelUnits
                .Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .OrderBy(x => x.Level).Select(p => new ResultUnitsForInsertProductModelOffGiftsDto
                {
                    NumIncludedFromPreviousLevel = p.Count,
                    Level = p.Level,
                    UnitId = p.UnitId,
                    UnitName = p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        p.BaseInfo.Name
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultUnitsForInsertProductModelOffGiftsDto>>()
        {
            Data = UnitsForPMSHReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = UnitsForPMSHReceiptValues.Count
        };
    }
}