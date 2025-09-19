namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.Common;

public class RequestSetSellFactorCircularDto
{
    public Guid SellFactorId { get; set; }
    public long? FactorCount { get; set; }
    public decimal? FactorPrice { get; set; }
}

