using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using System.Reflection;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithId;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithId;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithIdIraq;

public class GetCustomerTempWithIdIraqService : IGetCustomerTempWithIdIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerTempWithIdIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetCustomerTempWithIdIraqDto> GetCustomerTempWithIdIraq(RequestGetCustomerTempWithIdIraqDto Request)
    {
        try
        {
            ResultGetCustomerTempWithIdIraqDto userInfo = _context.UserInfoTemps
                .Where(x => x.ID == Request.CustomerId)
                .Select(p => new ResultGetCustomerTempWithIdIraqDto()
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Mobile = p.Mobile,
                    Gender = p.Gender,
                    NationalityId = p.NationalityId,
                    LanguageId = p.LanguageId,
                    NationalCode = p.NationalCode,
                    BirthDate = p.BirthDate,
                    DisplayName = p.DisplayName,
                    Email = p.Email,
                    Address = p.Address,
                    guild = _context.Guilds.Where(x=>x.Name.Contains(p.DisplayName)).Select(x=>x.ID).ToList()
                }).FirstOrDefault();

            return new ResultDto<ResultGetCustomerTempWithIdIraqDto>
            {
                IsSuccess = true,
                Message = "The record found",
                Data = userInfo,
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultGetCustomerTempWithIdIraqDto>
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetCustomerTempWithIdIraqDto(),
            };
        }
    }
}