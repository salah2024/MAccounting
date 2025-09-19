using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PlaceManagement;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerPlaceInfoIraq;

public class InsertCustomerPlaceInfoIraqService : IInsertCustomerPlaceInfoIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertCustomerPlaceInfoIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertCustomerPlaceInfoIraqDto> InsertCustomerPlaceInfoIraq(NewCustomerPlaceInfoIraqFrm Request)
    {
        try
        {
            clsCustomerPlaceInfo CustomerPlaceInfo = new clsCustomerPlaceInfo()
            {
                Name = Request.Name,
                Lang = Request.Lang,
                Lat = Request.Lat,
                Phone = Request.Phone,
                //PostalCode = Request.DistrictNumber == "" || Request.DistrictNumber == "-" ? Request.PostalCode : Request.DistrictNumber + " - " + Request.PostalCode,
                PostalCode = Request.PostalCode,
                Address = Request.Address,
                RouteId = Request.RouteId,
                UserInfoId = Request.UserId,
                Metrazh = Request.Metrazh,
                HasLicense = Request.HasLicense,
                OwnershipTypeId = Request.OwnershipTypeId,
                WholeSaler = Request.WholeSaler,
                
                //GuildId = Request.GuildId
                
            };
            _context.CustomerPlaceInfo.Add(CustomerPlaceInfo);

            clsCustomerPlaceInfoClass customerPlaceInfoClass = new clsCustomerPlaceInfoClass()
            {
                CustomerPlaceInfoId = CustomerPlaceInfo.ID,
                ClassId = Guid.Parse("BA1A9CD1-528C-425C-B31D-FD1B11B01719") //Request.CustomerPlaceInfoClassId
            };
            _context.CustomerPlaceInfoClasses.Add(customerPlaceInfoClass);
            clsCompanyInfo companyInfo = new clsCompanyInfo()
            {
                CustomerPlaceInfoId = CustomerPlaceInfo.ID,
                EconomicCode = Request.CompanyInfo.EconomicCode,
                RegisterCode = Request.CompanyInfo.RegisterCode,
                NationalCode = Request.CompanyInfo.NationalCode,
            };
            _context.CompanyInfos.Add(companyInfo);
            _context.SaveChanges();
            return new ResultDto<ResultInsertCustomerPlaceInfoIraqDto>()
            {
                IsSuccess = true,
                Message = "InsertSuccess",
                Data = new ResultInsertCustomerPlaceInfoIraqDto
                {
                    CustomerPlaceInfoId = CustomerPlaceInfo.ID
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = ex.Message;//"An error occurred while inserting";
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

            return new ResultDto<ResultInsertCustomerPlaceInfoIraqDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertCustomerPlaceInfoIraqDto()
            };
        }
    }
}