using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.UpdateCustomerPlaceInfoIraq;

public class UpdateCustomerPlaceInfoIraqService : IUpdateCustomerPlaceInfoIraqService
{
    private readonly IDataBaseContext _context;
    public UpdateCustomerPlaceInfoIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
    }

    public ResultDto UpdateCustomerPlaceInfoIraq(UpdateCustomerPlaceInfoIraqFrm Request)
    {
        var CurrentCustomerPlaceInfo = _context.CustomerPlaceInfo.FirstOrDefault(x => x.ID == Request.CustomerPlaceInfoId);
        if (CurrentCustomerPlaceInfo != null)
        {
            CurrentCustomerPlaceInfo.Name = Request.Name;
            CurrentCustomerPlaceInfo.Lang = Request.Lang;
            CurrentCustomerPlaceInfo.Lat = Request.Lat;
            CurrentCustomerPlaceInfo.Phone = Request.Phone;
            CurrentCustomerPlaceInfo.PostalCode = Request.PostalCode;
            CurrentCustomerPlaceInfo.Address = Request.Address;
            CurrentCustomerPlaceInfo.RouteId = Request.RouteId;
            CurrentCustomerPlaceInfo.Metrazh = Request.Metrazh;
            CurrentCustomerPlaceInfo.HasLicense = Request.HasLicense;
            CurrentCustomerPlaceInfo.OwnershipTypeId = Request.OwnershipTypeId;
            CurrentCustomerPlaceInfo.UpdateDateTime = DateTime.Now;
            //CurrentCustomerPlaceInfo.GuildId = Request.GuildId;

            var CurrentCompanyInfo = _context.CompanyInfos.FirstOrDefault(x => x.CustomerPlaceInfoId == Request.CustomerPlaceInfoId);
            if (CurrentCompanyInfo != null)
            {
                CurrentCompanyInfo.EconomicCode = Request.CompanyInfo.EconomicCode;
                CurrentCompanyInfo.RegisterCode = Request.CompanyInfo.RegisterCode;
                CurrentCompanyInfo.NationalCode = Request.CompanyInfo.NationalCode;
                CurrentCompanyInfo.UpdateDateTime = DateTime.Now;
            }

            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = "update was done correctly",
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = "can not find sending place",
            };
        }
    }
}