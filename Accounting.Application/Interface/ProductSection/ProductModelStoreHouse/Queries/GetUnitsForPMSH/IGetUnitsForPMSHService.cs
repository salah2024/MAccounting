using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetUnitsForPMSHReceiptValues;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Queries.GetUnitsForPMSH;

public interface IGetUnitsForPMSHService
{
    ResultDto<List<ResultUnitsForPMSHReceiptValuesDto>> GetUnitsForPMSHReceiptValues(RequestUnitsForPMSHReceiptValuesDto Request, ResultGetTokenDto resultGetTokenDto);
}