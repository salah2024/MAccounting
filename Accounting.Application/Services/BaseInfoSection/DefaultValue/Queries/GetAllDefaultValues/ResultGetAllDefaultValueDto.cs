namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;

public class ResultGetAllDefaultValueDto
{
    public Guid DefaultValueId { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    public string RelatedTo { get; set; }
    public string BaseInfoName { get; set; }
}