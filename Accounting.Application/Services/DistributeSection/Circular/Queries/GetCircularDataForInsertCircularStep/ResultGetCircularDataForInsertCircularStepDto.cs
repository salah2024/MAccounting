using Accounting.Domain.Entities.Commons.Enums.Distribute;

namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;

/// <summary>
/// خروجی گرفتن اطلاعات بخشنامه در بخش ایجاد پله بخشنامه
/// </summary>
public class ResultGetCircularDataForInsertCircularStepDto
{
    public Guid ProductModelId { get; set; }

    public CircularType CircularType { get; set; }
}