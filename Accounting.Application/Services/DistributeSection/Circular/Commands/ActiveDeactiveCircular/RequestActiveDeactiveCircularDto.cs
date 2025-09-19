namespace Accounting.Application.Services.DistributeSection.Circular.Commands.ActiveDeactiveCircular;

public class RequestActiveDeactiveCircularDto
{
    public Guid CircularId { get; set; }
    public bool ActiveDeactive { get; set; }
}
