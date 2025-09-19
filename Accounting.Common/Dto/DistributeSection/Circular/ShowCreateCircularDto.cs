using Accounting.Domain.Entities.Commons.Enums.Distribute;

namespace Accounting.Common.Dto.DistributeSection.Circular;

public class ShowCreateCircularDto
{
    public CircularType CircularType { get; set; }

    public Dictionary<Guid, string> Units { get; set; }
}