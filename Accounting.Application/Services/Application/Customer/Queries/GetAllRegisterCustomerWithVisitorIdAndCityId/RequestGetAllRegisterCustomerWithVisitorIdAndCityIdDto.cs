namespace Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;

public class RequestGetAllRegisterCustomerWithVisitorIdAndCityIdDto
{
    public Guid VisitorId { get; set; }
    public Guid? CityId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public FilterBy? filterBy { get; set; }
    public string? sortBy { get; set; } 
    public int Page { get; set; }
    public int PageSize { get; set; }
        
}

public class FilterBy
{
    public bool? gender { get; set; }
    public List<string>? keywords { get; set; }
    public List<string>? lstAllStoresRouteCustomer { get; set; }
    public int? placeInfoCount { get; set; }
    public List<string>? lstClassAllStoresCustomer { get; set; }
    public List<string>? lstAllGuildsTypeIds { get; set; }
    public int? maxPersonnelCountInAllStoresCustomer { get; set; }
    public bool? isAnyVideo { get; set; }
    public bool? isAnyPhoto { get; set; }
    public List<string>? lstAllSocialMediaTypeIds { get; set; }
    public bool? isConfirmed { get; set; }
}