using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithDetails;

public class ResulGetAllChequePaperWithDetailsDto
{
    public Guid Id { get; set; }
    public Guid StatusId { get; set; }
    public string SerialNumber { get; set; }
    public string StatusName { get; set; }
    public string ShenaseSayadi { get; set; }
    public clsUserInfo? ForUser { get; set; }
    public string? ForUserFullName { get; set; }
}
