using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;

namespace Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;

/// <summary>
/// گرفتن اطلاعات بخشنامه در بخش ایجاد پله بخشنامه
/// </summary>
public interface IGetCircularDataForInsertCircularStepService
{
    Task<ResultGetCircularDataForInsertCircularStepDto?> ExecuteAsync(Guid id);
}