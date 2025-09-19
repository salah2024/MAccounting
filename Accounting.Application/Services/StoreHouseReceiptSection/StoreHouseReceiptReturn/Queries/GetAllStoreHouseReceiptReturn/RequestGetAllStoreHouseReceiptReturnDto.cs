using Accounting.Common.Dto;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;

public class RequestGetAllStoreHouseReceiptReturnDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
