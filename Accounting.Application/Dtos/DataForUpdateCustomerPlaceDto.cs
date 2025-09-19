
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllPostForCustomer;

namespace Accounting.Application.Dtos;

public class DataForCreateCustomerPlacePersonnelDto
{
    public string CustomerFullName { get; set; }
    public string CustomerPlaceName { get; set; }
    public List<ResultGetAllPostForCustomerDto> Posts { get; set; }
    public List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdDto> PlaceInfoAllPersonnel { get; set; }
}

