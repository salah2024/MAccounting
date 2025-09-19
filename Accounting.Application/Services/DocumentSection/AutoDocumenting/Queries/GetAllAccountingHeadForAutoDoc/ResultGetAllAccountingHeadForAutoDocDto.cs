namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;

public class ResultGetAllAccountingHeadForAutoDocDto
{
    public Guid Id { get; set; }
    public string Name { get;set; }
    public string Code { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsNode { get; set; }
}
