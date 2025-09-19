using Accounting.Domain.Entities.Commons.Enums.Distribute;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetCircularStepWithId;

public class ResultGetCircularStepWithIdDto
{
    public Guid Id { get; set; }
    public SellType SellType { get; set; }
    public int? Count { get; set; }
    public Guid? UnitId { get; set; }
    public PrizeType PrizeType { get; set; }
    public decimal? Price { get; set; }
    public decimal? DiscountValue { get; set; }
    public Guid? DiscountTypeId { get; set; }
    public short? PaymentDeadLineDaysCount { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool IsActive { get; set; }

}