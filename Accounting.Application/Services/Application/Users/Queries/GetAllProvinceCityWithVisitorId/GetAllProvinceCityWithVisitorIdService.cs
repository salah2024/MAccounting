using Accounting.Application.Interface.Application.Users.Queries.GetAllProvinceCityWithVisitorId;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.Application.Users.Queries.GetAllProvinceCityWithVisitorId;

public class GetAllProvinceCityWithVisitorIdService: IGetAllProvinceCityWithVisitorIdService
{
    private readonly IDataBaseContext _context;

    public GetAllProvinceCityWithVisitorIdService(IDataBaseContext context)
    {
            _context = context;
        }
    public ResultDto<List<ResultGetAllProvinceCityWithVisitorIdDto>> GetAllProvinceCityWithVisitorId(RequestGetAllProvinceCityWithVisitorIdDto request)
    {
            var resultDto = new List<ResultGetAllProvinceCityWithVisitorIdDto>();
            var getAllCountryProvinceCity = _context.ProvinceCities.ToList();
            foreach (var country in getAllCountryProvinceCity.Where(pc => pc.ParentId == null))
            {
                foreach (var province in getAllCountryProvinceCity.Where(pc => pc.ParentId == country.ID))
                {
                    foreach (var city in getAllCountryProvinceCity.Where(pc => pc.ParentId == province.ID))
                    {
                        resultDto.Add(new ResultGetAllProvinceCityWithVisitorIdDto
                        {
                            CountryTitle = country.Name,
                            CountryId = country.ID,
                            ProvinceTitle = province.Name,
                            ProvinceId = province.ID,
                            CityTitle = city.Name,
                            CityId = city.ID
                        });
                    }
                }
            }
            
            return new ResultDto<List<ResultGetAllProvinceCityWithVisitorIdDto>>()
            {
                IsSuccess = true,
                Message = "success",
                ListCount = resultDto.Count,
                Data = resultDto

            };

        }
}