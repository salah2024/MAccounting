using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;

public class AllBooksWithAccountingheadIdDto
{
    public DateTime Date { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public long DocNumber { get; set; }
    public Guid DocId { get; set; }
    public string AccountHeadCode { get; set; }
    public string AccountHeadName { get; set; }
    public string Description { get; set; }
    public string? FactorCode { get; set; }
    public decimal DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public Guid AccountingHeadId { get; set; }
    public Guid? RecordId { get; set; }
    public string ParentName { get; set; }
    public FactorType? factorType { get; set; }
    public string? UserFullName { get; set; }
}
