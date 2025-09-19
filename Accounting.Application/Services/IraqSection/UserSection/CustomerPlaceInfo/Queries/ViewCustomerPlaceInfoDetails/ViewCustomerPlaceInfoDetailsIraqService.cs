using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.ViewCustomerPlaceInfoDetails;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.ViewCustomerPlaceInfoDetailsIraq;

public class ViewCustomerPlaceInfoDetailsIraqService : IViewCustomerPlaceInfoDetailsIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ViewCustomerPlaceInfoDetailsIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultCustomerPlaceInfoForDetailsIraqDto> ViewCustomerPlaceInfoDetailsIraq(RequestCustomerPlaceInfoForDetailsIraqDto Request)
    {
        var qryCustomerPlaceInfo = _context.CustomerPlaceInfo.Include(x => x.CompanyInfo).Where(x => x.ID == Request.CustomerPlaceInfoId)
            .Select(p => new ResultCustomerPlaceInfoForDetailsIraqDto()
            {
                Name = p.Name,
                Lang = p.Lang,
                Lat = p.Lat,
                Phone = p.Phone,
                PostalCode = p.PostalCode,
                RouteName = p.Route.Name,
                AreaName = p.Route.Area.Name,
                CityName = p.Route.Area.ProvinceCity.Name,
                ProvinceName = _context.ProvinceCities.Where(z => z.ID == p.Route.Area.ProvinceCity.ParentId).FirstOrDefault().Name,
                CountryName = _context.ProvinceCities.Where(k => k.ID == (_context.ProvinceCities.Where(z => z.ID == p.Route.Area.ProvinceCity.ParentId)
                    .FirstOrDefault().ParentId)).FirstOrDefault().Name,
                Address = p.Address,
                lstGuildNames = p.CustomerPlaceInfoGuilds.Select(x => x.Guild.Name).ToList(),
                CompanyInfo = new ResultCustomerPlaceInfoCompanyInfoForDetailsIraqDto
                {
                    EconomicCode = p.CompanyInfo.EconomicCode,
                    NationalCode = p.CompanyInfo.NationalCode,
                    RegisterCode = p.CompanyInfo.RegisterCode
                },
            }).AsQueryable();
        if (qryCustomerPlaceInfo.Count() != 0)
        {
            ResultCustomerPlaceInfoForDetailsIraqDto ResultCustomerPlaceInfo = qryCustomerPlaceInfo.FirstOrDefault();
            return new ResultDto<ResultCustomerPlaceInfoForDetailsIraqDto>()
            {
                Data = ResultCustomerPlaceInfo,
                IsSuccess = true,
                Message = "the record found",
            };
        }
        else
        {
            return new ResultDto<ResultCustomerPlaceInfoForDetailsIraqDto>()
            {
                Data = new ResultCustomerPlaceInfoForDetailsIraqDto(),
                IsSuccess = false,
                Message = "the record not found",
            };
        }
    }
}