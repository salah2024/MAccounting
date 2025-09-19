namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;

public class ResultGetAllAccountingHeadDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string QuickCode { get; set; }
    public bool IsHasChild { get; set; }
    public ResultGetAllAccountingHeadDetailedValueDto ResultGetAllAccountingHeadDetailedValue { get; set; }

}
public class ResultGetAllAccountingHeadDetailedValueDto
{
    public string? Color { get; set; }
    public Guid? IsUserId { get; set; }
    public Guid? IsProductModelId { get; set; }
    public int? IsProductModelCount { get; set; }
    public string? IsAccountingNumber { get; set; }
}