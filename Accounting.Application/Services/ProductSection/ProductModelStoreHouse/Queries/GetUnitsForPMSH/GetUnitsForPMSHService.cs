using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetUnitsForPMSH;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Queries.GetUnitsForPMSH;

public class GetUnitsForPMSHService : IGetUnitsForPMSHService
{
    private readonly IDataBaseContext _context;
    public GetUnitsForPMSHService(IDataBaseContext context)
    {
            _context = context;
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
                        UnitBaseName = p.BaseInfo.Name,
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