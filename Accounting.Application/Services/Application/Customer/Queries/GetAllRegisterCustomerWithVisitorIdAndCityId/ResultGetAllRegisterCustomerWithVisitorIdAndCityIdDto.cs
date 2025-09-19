namespace Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;

public class ResultGetAllRegisterCustomerWithVisitorIdAndCityIdDto
{
    public Guid CustomerId { get; set; }
    public Guid LanguageId { get; set; }
    public Guid NationalityId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool Gender { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? BirthDate { get; set; }
    public Guid? CreatorId { get; set; }
    public string? NationalCode { get; set; }
    public string? UpdateTime { get; set; }
    public string? InsertDate { get; set; }
    public List<string>? Keywords { get; set; }
    public List<string>? lstAllStoresRouteCustomer { get; set; }
    public int? PlaceInfoCount { get; set; }
    public List<string>? lstClassAllStoresCustomer { get; set; }
    public List<string>? lstAllGuildsTypeIds { get; set; }
    public int? MaxPersonnelCountInAllStoresCustomer { get; set; }
    public bool? IsAnyVideo { get; set; }
    public bool? IsAnyPhoto { get; set; }
    public List<string>? lstAllSocialMediaTypeIds { get; set; }
    public double? CustomerMaxOrderSize { get; set; }
    public long? CreationSequence { get; set; }
    public long? UpdateSequence { get; set; }
    public bool IsConfirmed { get; set; }
    public bool IsDeleted { get; set; }
    public bool? HasTelegram { get; set; }
    public bool? HasWhatsApp { get; set; }
    public string? ConfirmedTime { get; set; }
}