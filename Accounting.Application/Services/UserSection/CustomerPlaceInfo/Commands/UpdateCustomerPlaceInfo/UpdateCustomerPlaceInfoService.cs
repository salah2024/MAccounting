using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;

public class UpdateCustomerPlaceInfoService : IUpdateCustomerPlaceInfoService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateCustomerPlaceInfoService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateCustomerPlaceInfo(UpdateCustomerPlaceInfoFrm Request)
    {
        try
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
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}