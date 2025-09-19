namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.UpdateSellFactor;

public class RequestForGetAllPriceSellFactorDto
{
    public Guid SellFactorId { get; set; }
    public bool? HasTaxAndToll { get; set; }
    public decimal? Off { get; set; }
    public string OffTypeName { get; set; }
    public decimal? AllCount { get; set; }
}
