using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.User.Queries.GetUserAddressWithUserId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Application.Services.Store.User.Queries.GetUserAddressWithUserId;

public class GetUserAddressWithUserIdService : IGetUserAddressWithUserIdService
{
    private IDataBaseContext _context;

    public GetUserAddressWithUserIdService(IDataBaseContext context)
    {
        _context = context;
    }

    private string GetCityName(string CoPrCi, Guid? ProvinceCityId)
    {
        clsProvinceCity ProvinceCity = _context.ProvinceCities.Where(x => x.ID == ProvinceCityId).FirstOrDefault();
        if (ProvinceCity.ParentId != null)
        {
            CoPrCi += ProvinceCity.Name + ",";
            CoPrCi = GetCityName(CoPrCi, ProvinceCity.ParentId);
        }
        else
            CoPrCi += ProvinceCity.Name + ",";
        return CoPrCi;
    }

    public ResultDto<ResultGetUserAddressWithUserIdDto> GetUserAddressWithUserId(RequestGetUserAddressWithUserIdDto Request)
    {
        var UserAddress = _context.Users.Where(x => x.Id == Request.UserId).Select(item => new ResultGetUserAddressWithUserIdDto
        {
            FullName = item.FirstName + " " + item.LastName,
            MobileNumber = item.PhoneNumber,
            lstSelfAddress = item.UserAddress.Select(UA => new ResultSelfAddressDto
            {
                Id = UA.ID,
                RouteId = UA.RouteId,
                CityId = UA.ProvinceCityId,
                Route = UA.Route.Name,
                Area = UA.Area.Name,
                PostalCode = UA.PostalCode,
                Address = UA.Address,
                PhoneNumber = UA.PhoneNumber
            }).ToList(),
            lstPlaceAddress = item.CustomerPlaceInfos.Select(PA => new ResultPlaceAddressDto
            {
                Id = PA.ID,
                RouteId = PA.RouteId,
                CityId = PA.Route.Area.ProvinceCityId,
                Route = PA.Route.Name,
                Area = PA.Route.Area.Name,
                PostalCode = PA.PostalCode,
                Address = PA.Address,
                PhoneNumber = PA.Phone
            }).ToList()
        }).FirstOrDefault();

        if (UserAddress.lstSelfAddress.Count != 0)
        {
            foreach (var item in UserAddress.lstSelfAddress)
            {
                string str = GetCityName("", item.CityId);
                string[] strSplit = str.Split(',');
                string newStr = "";
                if (strSplit.Length != 2)
                {
                    for (int i = strSplit.Length - 1; i >= 0; i--)
                    {
                        newStr += strSplit[i] + ",";
                    }
                }
                item.CountryProviceCity = newStr;
            }
        }
        if (UserAddress.lstPlaceAddress.Count != 0)
        {
            foreach (var item in UserAddress.lstPlaceAddress)
            {
                item.CountryProviceCity = GetCityName("", item.CityId);
                string str = GetCityName("", item.CityId);
                string[] strSplit = str.Split(',');
                string newStr = "";
                if (strSplit.Length != 2)
                {
                    for (int i = strSplit.Length - 1; i >= 0; i--)
                    {
                        newStr += strSplit[i] + ",";
                    }
                }
                item.CountryProviceCity = newStr;
            }
        }

        return new ResultDto<ResultGetUserAddressWithUserIdDto>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = UserAddress,
        };
    }
}
public class ResultGetUserAddressWithUserIdDto
{
    public string FullName { get; set; }
    public string MobileNumber { get; set; }
    public List<ResultSelfAddressDto> lstSelfAddress { get; set; }
    public List<ResultPlaceAddressDto> lstPlaceAddress { get; set; }
}

public class ResultSelfAddressDto
{
    public Guid Id { get; set; }
    public string PostalCode { get; set; }
    public string CountryProviceCity { get; set; }
    public Guid? CityId { get; set; }
    public string Area { get; set; }
    public string Route { get; set; }
    public Guid? RouteId { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
}
public class ResultPlaceAddressDto
{
    public Guid Id { get; set; }
    public string PostalCode { get; set; }
    public string CountryProviceCity { get; set; }
    public Guid? CityId { get; set; }
    public string Area { get; set; }
    public string Route { get; set; }
    public Guid? RouteId { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
}
public class RequestGetUserAddressWithUserIdDto
{
    public Guid UserId { get; set; }
}