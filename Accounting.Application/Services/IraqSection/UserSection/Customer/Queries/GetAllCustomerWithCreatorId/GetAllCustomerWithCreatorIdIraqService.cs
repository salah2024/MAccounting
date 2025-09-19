using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorIdIraq;

public class GetAllCustomerWithCreatorIdIraqService: IGetAllCustomerWithCreatorIdIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCustomerWithCreatorIdIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllCustomerWithCreatorIdIraqDto>> GetAllCustomerWithCreatorIdIraq(RequestGetAllCustomerWithCreatorIdIraqDto request)
    {
        try
        {
            int rowsCount = 0;
            List<ResultGetAllCustomerWithCreatorIdIraqDto> lstResultAllCustomers = new List<ResultGetAllCustomerWithCreatorIdIraqDto>();
            var qryResultAllCustomers = _context.Users.Include(p => p.UserIdentity)
                .Where(x=>x.CreatorId == request.CreatorId)
                .Select(p => new ResultGetAllCustomerWithCreatorIdIraqDto()
                {
                    CustomerId = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    BirthDate = p.BirthDate,
                    Email = p.Email,
                    Mobile = p.PhoneNumber,
                    DisplayName = p.DisplayName,
                    CustomerName = p.UserIdentity.UserName,
                    IsActive = p.IsActive,
                    NationalCode = p.NationalCode,
                    DefaultLanguageName = p.Language.Name,
                    Address = p.Address,
                    lstCustomerGroups = _context.UserInfoUserGroups.Include(x => x.UserGroup)
                        .Where(x => x.UserInfoId == p.Id)
                        .Select(x => new AllCustomerGroupsDto
                        {
                            GroupName = x.UserGroup.Name,
                        }).ToList(),
                    lstCustomerGuilds = _context.UserInfoGuildses.Include(x => x.Guilds)
                        .Where(x => x.UserInfoId == p.Id)
                        .Select(x => new AllCustomerGuildsDto
                        {
                            GuildName = x.Guilds.Name,
                        }).ToList(),
                    lstCustomerPlaceInfos = _context.CustomerPlaceInfo.Include(x => x.CompanyInfo)
                        .Where(x => x.UserInfoId == p.Id)
                        .Select(x => new AllCustomerPlaceInfoDto
                        {
                            PlaceName = x.Name,
                            IsCompany = x.CompanyInfo.EconomicCode != "" ? true : false
                        }).ToList(),

                    lstCreditLimits = _context.CreditLimitForCustomers
                        .Where(x => x.UserInfoId == p.Id && x.IsActive == true)
                        .Select(x => new CreditLimitForCustomerActiveForCustomerListDto
                        {
                            Amount = x.Amount,
                            IsCash = x.IsCash,
                        }).ToList(),
                }).ToList();

            return new ResultDto<List<ResultGetAllCustomerWithCreatorIdIraqDto>>()
            {
                IsSuccess = true,
                Message = "",
                Data = qryResultAllCustomers
            };
        }
        catch (Exception e)
        {
            return new ResultDto<List<ResultGetAllCustomerWithCreatorIdIraqDto>>()
            {
                IsSuccess = false,
                Message = e.Message,
                Data = new List<ResultGetAllCustomerWithCreatorIdIraqDto>()
            };
        }
    }
}