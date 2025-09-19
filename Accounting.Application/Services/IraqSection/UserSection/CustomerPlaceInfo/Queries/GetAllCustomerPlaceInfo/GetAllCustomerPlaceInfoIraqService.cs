using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Accounting.Common.Constants;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfo;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfoIraq;

public class GetAllCustomerPlaceInfoIraqService : IGetAllCustomerPlaceInfoIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllCustomerPlaceInfoIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllCustomerPlaceInfoIraqDto>> GetAllCustomerPlaceIraq(RequestGetAllCustomerPlaceInfoIraqDto Request)
    {
        //try
        //{
        int rowsCount = 0;
        List<ResultGetAllCustomerPlaceInfoIraqDto> lstAllCustomerPlace = _context.CustomerPlaceInfo.Include(x => x.CompanyInfo)
            .Include(x => x.OwnershipType).Include(x => x.CustomerPlaceInfoClasses).ThenInclude(x => x.Class)
            .Where(x => x.UserInfoId == Request.UserId).Select(x => new ResultGetAllCustomerPlaceInfoIraqDto
            {
                CustomerPlaceInfoMediaId = x.CustomerPlaceMedias.Select(x => x.ID).FirstOrDefault(),
                CustomerPlaceInfoId = x.ID,
                Address = x.Address,
                Name = x.Name,
                Phone = x.Phone,
                PostalCode = x.PostalCode,
                Lang = x.Lang,
                Lat = x.Lat,
                RouteName = x.Route.Name,
                AreaName = x.Route.Area.Name,
                CityName = x.Route.Area.ProvinceCity.Name,
                lstGuildNames = x.CustomerPlaceInfoGuilds.Select(x => x.Guild.Name).ToList(),
                ProvinceName = _context.ProvinceCities.Where(z => z.ID == x.Route.Area.ProvinceCity.ParentId).FirstOrDefault().Name,
                CountryName = _context.ProvinceCities.Where(k => k.ID == (_context.ProvinceCities.Where(z => z.ID == x.Route.Area.ProvinceCity.ParentId)
                    .FirstOrDefault().ParentId)).FirstOrDefault().Name,
                IsCompany = _context.CompanyInfos.Where(t => t.CustomerPlaceInfoId == x.ID).FirstOrDefault().RegisterCode == "" ? false : true,
                Metrazh = x.Metrazh,
                OwnershipTypeId = x.OwnershipTypeId,
                OwnershipTypeName = x.OwnershipType.Name,
                HasLicense = x.HasLicense,
                IsConfirm = x.Confirm,
                WholeSalerName = x.WholeSaler == true ? "عمده فروش" : "خرده فروش",
                Classes = x.CustomerPlaceInfoClasses.Where(x=>x.IsActive==true).Select(Class => new GetAllClassForCustomerPlaceInfoIraqDto
                {
                    ClassId = Class.ClassId,
                    ClassName = Class.Class.Name
                }).ToList(),
                CompanyInfo = new ResultGetAllCustomerPlaceInfoCompanyInfoIraqDto
                {
                    EconomicCode = x.CompanyInfo.EconomicCode,
                    NationalCode = x.CompanyInfo.NationalCode,
                    RegisterCode = x.CompanyInfo.RegisterCode
                }
            }).ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllCustomerPlaceInfoIraqDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstAllCustomerPlace,
            ListCount = rowsCount
        };
        //}
        //catch (Exception ex)
        //{
        //    LoggedSave loggedSave = new LoggedSave(_appLogService);
        //    string strMessage = "An error occurred while listing";
        //    Guid UserId = new Guid();
        //    LoggPropertyDto loggProperty = new LoggPropertyDto
        //    {
        //        Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
        //        Message = ex.Message,
        //        Logger = UserId.ToString(),
        //        logLevel = LogLevel.Error,
        //        ApplicationName = "Error"
        //    };
        //    loggedSave.LoggedSaveMethod(loggProperty);

        //    return new ResultDto<List<ResultGetAllCustomerPlaceInfoIraqDto>>()
        //    {
        //        IsSuccess = true,
        //        Message = strMessage,
        //        Data = new List<ResultGetAllCustomerPlaceInfoIraqDto>(),
        //        ListCount = 0
        //    };
        //}
    }
}