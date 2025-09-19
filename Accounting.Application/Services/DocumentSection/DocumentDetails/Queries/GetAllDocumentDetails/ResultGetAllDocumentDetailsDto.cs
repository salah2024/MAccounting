using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;

public class ResultGetAllDocumentDetailsDto
{
    public Guid DocumentDetailsId { get; set; }
    public string AccountingHeadCode { get; set; }
    public Guid AccountingHeadId { get; set; }
    public string AccountingHeadName { get; set; }
    public List<AllAccountingHeadForDDDto> accountingHeadForDD { get; set; }
    public List<CostCenterItemNameForDocumentDetailsListDto> lstCostCenterItemsName { get; set; }
    public string UserInfoFullName { get; set; }
    public string OtherCurrencyTypeName { get; set; }
    public decimal DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public string Description { get; set; }
    //public clsDocumentDetailsRequiredDetailedValue DocumentDetailsRequiredDetailedValue { get; set; }

    public string Color { get; set; }
    public string Properties { get; set; }
    public string Size { get; set; }
    public string Weight { get; set; }
    public string Storehouse { get; set; }
    public string ProductName { get; set; }
    public long ProductModelStockCount { get; set; }
    public string AccountingNumber { get; set; }
    public List<AllDocumentDetailsFilesDto> lstFiles { get; set; }
}

//public class DocumentDetailsRequiredDetailedValueDto
//{
//    public string Color { get; set; }
//    public string Properties { get; set; }
//    public string Size { get; set; }
//    public string Weight { get; set; }
//    public string Storehouse { get; set; }
//    public Guid ProductModelStockId { get; set; }
//    public string ProductModelName { get; set; }
//    public long ProductModelStockCount { get; set; }
//    public string AccountingNumber { get; set; }
//}