using System.Numerics;

namespace Accounting.Application.Services.RouteSection.Area.GetAllArea.Queries;

public class ResultGetAllAreaDto
{
    public Guid AreaId { get; set; }
    public BigInteger Order { get; set; }
    public string AreaName { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public Guid? CityId { get; set; }
    public bool IsDelete { get; set; }
}