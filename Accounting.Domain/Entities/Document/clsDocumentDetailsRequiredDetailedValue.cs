using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.Document;

[Table("tblDocumentDetailsRequiredDetailedValue")]
public class clsDocumentDetailsRequiredDetailedValue:clsBaseEntity
{
    [ForeignKey("DocumentDetails")]
    public Guid DocumentDetailsId { get; set; }
    public clsDocumentDetails DocumentDetails { get; set; }
    public string? Color { get; set; }
    public string? Properties { get; set; }
    public string? Size { get; set; }
    public string? Weight { get; set; }
    public string? Storehouse { get; set; }
    [ForeignKey("ProductModelStock")]
    public Guid? ProductModelStockId { get; set; }
    public clsProductModelStock? ProductModelStock { get; set; }
    [ForeignKey("CustomerPlaceInfo")]
    public Guid? CustomerPlaceInfoId { get; set; }
    public clsCustomerPlaceInfo? CustomerPlaceInfo { get; set; }
    public string? ProductName { get; set; } 
    public string? CustomerPlaceName { get; set; } 
    public long? ProductModelStockCount { get; set; }
    public string? AccountingNumber { get; set; }
}
