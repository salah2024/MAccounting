namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;

public class PTMChequePaperForGetSellFactorWithDetailsDto
{
    public string BackNumber { get; set; }
    public decimal Value { get; set; }
    public decimal ValueInBaseCurrency { get; set; }
    public string SerialNumber { get; set; }
    public Guid UserId { get; set; }
    public string OwnerCheque { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Description { get; set; }
}