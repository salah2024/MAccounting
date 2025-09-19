namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;

public class ResultGetAllUsersInSupplierForInsertSCDto
{
    public Guid Id { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
    public string? CustomerPlaceInfoName { get; set; }
    public string Name { get; set; }
    public string Number { get; set; }
    public Guid? PostId { get; set; }
    public string? PostName { get; set; }

}
