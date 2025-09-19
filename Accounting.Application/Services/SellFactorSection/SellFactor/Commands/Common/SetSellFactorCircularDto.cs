namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.Common;

public class SetSellFactorCircularDto
{
    public string MessageForExistPrize { get; set; }
    public Guid? OffTypeOnCircularId { get; set; }
    public decimal? OffOnCircular { get; set; }
}

