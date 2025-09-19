using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Distribute;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;

public class CurrentPMCircularInSellFactorDto
{
    public int Code { get; set; }
    public CircularType CircularType { get; set; }
    public Guid? ProductModelId { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public Guid FinancialYearId { get; set; }
    public Guid ReceiverId { get; set; }
    public List<clsCircularStep> CircularSteps { get; set; }
    public List<Guid> lstPropertySubProperty { get; set; }
}
