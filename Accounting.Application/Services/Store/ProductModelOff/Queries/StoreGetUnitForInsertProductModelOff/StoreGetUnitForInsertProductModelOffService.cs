using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetUnitForProductModelOff;

public class StoreGetUnitForInsertProductModelOffService: IStoreGetUnitForInsertProductModelOffService
{
    private readonly IDataBaseContext _context;
    public StoreGetUnitForInsertProductModelOffService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultUnitsForInsertProductModelOffDto> GetUnitForInsertProductModelOff(RequestUnitsForInsertProductModelOffDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        var UnitsForPMSHReceiptValues =
            _context.ProductModelUnits
                .Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .OrderByDescending(x => x.Level).Select(p => new ResultUnitsForInsertProductModelOffDto
                {
                    NumIncludedFromPreviousLevel = p.Count,
                    Level = p.Level,
                    UnitId = p.UnitId,
                    UnitName = p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        p.BaseInfo.Name
                }).FirstOrDefault();

        string strMessage = "The list was returned correctly";
        return new ResultDto<ResultUnitsForInsertProductModelOffDto>()
        {
            Data = UnitsForPMSHReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = 1
        };
    }
}