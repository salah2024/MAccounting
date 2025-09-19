using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.GetCustomerPlaceInfoWithId;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceInfoWithId;

public class GetCustomerPlaceInfoWithIdService : IGetCustomerPlaceInfoWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerPlaceInfoWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultCustomerPlaceInfoDto> GetCustomerPlaceInfoWithId(RequestCustomerPlaceInfoDto Request)
    {
        var qryCustomerPlaceInfo = _context.CustomerPlaceInfo.Include(x => x.CompanyInfo).Where(x => x.ID == Request.CustomerPlaceInfoId)
            .Select(p => new ResultCustomerPlaceInfoDto()
            {
                Name = p.Name,
                Lang = p.Lang,
                Lat = p.Lat,
                Phone = p.Phone,
                PostalCode = p.PostalCode,
                RouteId = p.RouteId,
                AreaId = p.Route.AreaId,
                CityId = p.Route.Area.ProvinceCityId,
                ProvinceId = _context.ProvinceCities.Where(z => z.ID == p.Route.Area.ProvinceCity.ParentId).FirstOrDefault().ID,
                CountryId = _context.ProvinceCities.Where(k => k.ID == (_context.ProvinceCities.Where(z => z.ID == p.Route.Area.ProvinceCity.ParentId)
                    .FirstOrDefault().ParentId)).FirstOrDefault().ID,
                GuildIdNames = p.CustomerPlaceInfoGuilds.Select(x => new CustomerPlaceInfoGuildsDto { GuildId = x.GuildId, GuildName = x.Guild.Name }).ToList(),
                Address = p.Address,
                HasLicense = p.HasLicense,
                Metrazh = p.Metrazh,
                OwnershipTypeId = p.OwnershipTypeId,
                IsCompany = _context.CompanyInfos.Where(t => t.CustomerPlaceInfoId == p.ID).FirstOrDefault().RegisterCode == "" ? false : true,
                CompanyInfo = new ResultCustomerPlaceInfoCompanyInfoDto
                {
                    EconomicCode = p.CompanyInfo.EconomicCode,
                    NationalCode = p.CompanyInfo.NationalCode,
                    RegisterCode = p.CompanyInfo.RegisterCode
                },
            }).AsQueryable();
        if (qryCustomerPlaceInfo.Count() != 0)
        {
            ResultCustomerPlaceInfoDto ResultCustomerPlaceInfo = qryCustomerPlaceInfo.FirstOrDefault();
            return new ResultDto<ResultCustomerPlaceInfoDto>()
            {
                Data = ResultCustomerPlaceInfo,
                IsSuccess = true,
                Message = "the record found",
            };
        }
        else
        {
            return new ResultDto<ResultCustomerPlaceInfoDto>()
            {
                Data = new ResultCustomerPlaceInfoDto(),
                IsSuccess = false,
                Message = "the record not found",
            };
        }
    }
}