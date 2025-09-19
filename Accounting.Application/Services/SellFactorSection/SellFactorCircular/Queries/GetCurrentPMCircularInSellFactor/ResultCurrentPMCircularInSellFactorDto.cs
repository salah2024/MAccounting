using Accounting.Domain.Entities.Commons.Enums.Distribute;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;

public class ResultCurrentPMCircularInSellFactorDto
{
    public PrizeType PrizeType { get; set; }
    public decimal? DiscountValue { get; set; }
    public string? DiscountTypeName { get; set; }
    public Guid? DiscountTypeId { get; set; }
    public List<PMPrizeForCircularInSellFactorDto>? lstPMPrize { get; set; }
    public short? PaymentDeadLineDaysCount { get; set; }
}
