using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteAppIraq;

public class GetCustomerWithFullNameOrMobileForSiteAppIraqService: IGetCustomerWithFullNameOrMobileForSiteAppIraqService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCustomerWithFullNameOrMobileForSiteAppIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto>> GetCustomerWithFullNameOrMobileForSiteAppIraq(RequestGetCustomerWithFullNameOrMobileForSiteAppIraqDto request)
    {
        try
        {
            List<ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto> lstUserInfo =
                new List<ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto>();
            var aaa = _context.UserInfoTemps.ToList();

            var getInfoCustomer = _context.UserInfoTemps.Select(item =>
                new ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto()
                {
                    Id = item.ID,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    BirthDate = item.BirthDate,
                    Gender = item.Gender,
                    Mobile = item.Mobile,
                    NationalCode = item.NationalCode,
                    lstGild = _context.Guilds.FirstOrDefault(x=>x.Name.Contains(item.DisplayName)).ID
                }).AsQueryable();
            if (request.FirstName != null && request.LastName != null && request.Mobile == null)
            {
                lstUserInfo = getInfoCustomer
                    .Where(c => c.FirstName.Contains(request.FirstName) && c.LastName.Contains(request.LastName)).ToList();
            }else if (request.FirstName == null && request.LastName == null && request.Mobile != null)
            {
                lstUserInfo = getInfoCustomer
                    .Where(c => c.Mobile.Contains(request.Mobile)).ToList();
            }else if (request.FirstName != null && request.LastName != null && request.Mobile != null)
            {
                lstUserInfo = getInfoCustomer
                    .Where(c => c.FirstName.Contains(request.FirstName) && c.LastName.Contains(request.LastName) && c.Mobile.Contains(request.Mobile)).ToList();
            }
            else if(request.FirstName != null && request.LastName == null && request.Mobile == null)
            {
                lstUserInfo = getInfoCustomer
                    .Where(c => c.FirstName.Contains(request.FirstName)).ToList();
            }
            else if (request.FirstName == null && request.LastName != null && request.Mobile == null)
            {
                lstUserInfo = getInfoCustomer
                    .Where(c => c.LastName.Contains(request.LastName)).ToList();
            }
            if(request.FirstName == null && request.LastName == null && request.Mobile == null)
            {

            }
            else
            {

            }

            return new ResultDto<List<ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto>>()
            {
                IsSuccess = true,
                Message = "data success",
                Data = lstUserInfo
            };
        }
        catch (Exception e)
        {
            return new ResultDto<List<ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto>>()
            {
                IsSuccess = false,
                Message = "",
                Data = new List<ResultGetCustomerWithFullNameOrMobileForSiteAppIraqDto>()
            };
        }
    }
}