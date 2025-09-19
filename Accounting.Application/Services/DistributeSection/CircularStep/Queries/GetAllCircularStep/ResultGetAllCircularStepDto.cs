namespace Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetAllCircularStep;

public class ResultGetAllCircularStepDto
{
    public Guid Id { get; set; }
    public string SellTypeName { get; set; }
    public int? Count { get; set; }
    public string? UnitName { get; set; }
    public string PrizeTypeName { get; set; }
    public decimal? Price { get; set; }
    public decimal? DiscountValue { get; set; }
    public string? DiscountTypeName { get; set; }
    public short? PaymentDeadLineDaysCount { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string IsActiveName { get; set; }
}
