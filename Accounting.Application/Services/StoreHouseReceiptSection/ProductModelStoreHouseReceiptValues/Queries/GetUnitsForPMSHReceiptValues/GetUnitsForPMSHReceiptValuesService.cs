using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;



public class GetUnitsForPMSHReceiptValuesService : IGetUnitsForPMSHReceiptValuesService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetUnitsForPMSHReceiptValuesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultUnitsForPMSHReceiptValuesDto>> GetUnitsForPMSHReceiptValues(RequestUnitsForPMSHReceiptValuesDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var UnitsForPMSHReceiptValues =
            _context.ProductModelUnits
                .Where(x => x.ProductModelId == Request.ProductModelId && x.IsActive == true)
                .OrderBy(x => x.Level).Select(p => new ResultUnitsForPMSHReceiptValuesDto
                {
                    NumIncludedFromPreviousLevel = p.Count,
                    Level = p.Level,
                    UnitId = p.UnitId,
                    UnitBaseName=p.BaseInfo.Name,
                    UnitName = p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               p.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.BaseInfo.Name
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultUnitsForPMSHReceiptValuesDto>>()
        {
            Data = UnitsForPMSHReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = UnitsForPMSHReceiptValues.Count
        };
    }
}
