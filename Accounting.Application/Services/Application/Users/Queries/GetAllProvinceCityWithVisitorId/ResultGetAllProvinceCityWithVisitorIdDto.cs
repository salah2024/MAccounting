namespace Accounting.Application.Services.Application.Users.Queries.GetAllProvinceCityWithVisitorId;

public class ResultGetAllProvinceCityWithVisitorIdDto
{
    public string CountryTitle { get; set; }
    public Guid CountryId { get; set; }
    public string ProvinceTitle { get; set; }
    public Guid ProvinceId { get; set; }
    public string CityTitle { get; set; }
    public Guid CityId { get; set; }
}