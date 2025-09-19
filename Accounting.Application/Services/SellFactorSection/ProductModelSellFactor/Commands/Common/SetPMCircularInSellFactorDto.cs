namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.Common;

public class SetPMCircularInSellFactorDto
{
    public string MessageForExistPrize { get; set; }
    public Guid? OffTypeOnCircularId { get; set; }
    public decimal? OffOnCircular { get; set; }
}
