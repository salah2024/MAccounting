using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;

public class RequestAllProvinceCityDto
{
    public Guid? ProvinceCityId { get; set; }
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

}