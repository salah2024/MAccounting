namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;

public class ResultGetSHRRInStoreHouseReceiptReturnDto
{
    public bool? Confirm { get; set; }
    public List<ResultGetAllPMInStoreHouseReceiptReturnDto> lstPMIInSHRR { get; set; }
}