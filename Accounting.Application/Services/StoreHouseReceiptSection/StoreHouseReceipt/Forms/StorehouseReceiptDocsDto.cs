using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;

public class StorehouseReceiptDocsDto
{
    public string DocName { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}