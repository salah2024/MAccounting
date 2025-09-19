using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithDocumentId;

public class ResultGetDocumentWithDocumentIdDto
{
    public Guid DocumentId { get; set; }
    public string Number { get; set; }
    public string Comment { get; set; }
    public DateTime Date { get; set; }
    public string TypeName { get; set; }
    public string OtherCurrencyTypeName { get; set; }
    public decimal AllDebtorAmount { get; set; }
    public decimal AllCreditorAmount { get; set; }
    public string? FactorCode { get; set; }
    public FactorType? factorType { get; set; }
    public string? factorTypeName { get; set; }
    public Guid? RecordId { get; set; }
}