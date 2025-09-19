namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;

public class RequestForInsertAutoDocDto
{
    public decimal? SellPrice { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; }
    public long Count { get; set; }
}