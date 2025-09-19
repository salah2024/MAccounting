namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;

public class ResultDefaultValueDto
{
    public string Key { get; set; }
    public string Value { get; set; }
    public string RelatedTo { get; set; }
    public Guid BaseInfoId { get; set; }
}