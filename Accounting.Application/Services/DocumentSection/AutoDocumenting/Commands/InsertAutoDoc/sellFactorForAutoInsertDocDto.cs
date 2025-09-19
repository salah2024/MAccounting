namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;

public class sellFactorForAutoInsertDocDto
{
    public Guid ID { get; set; }
    public decimal? AllPrice { get; set; }
    public decimal? AllPricePaied { get; set; }
    public Guid? BuyerId { get; set; }
}