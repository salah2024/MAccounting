using Accounting.Common.Dto;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;

public class RequestGetAllStoreHouseReceiptDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}