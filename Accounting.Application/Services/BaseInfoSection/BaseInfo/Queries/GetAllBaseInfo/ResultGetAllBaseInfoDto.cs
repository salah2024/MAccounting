namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;

public class ResultGetAllBaseInfoDto
{
    public Guid BaseInfoId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string BaseInfoTypeName { get; set; }
    public int Order { get; set; }
}