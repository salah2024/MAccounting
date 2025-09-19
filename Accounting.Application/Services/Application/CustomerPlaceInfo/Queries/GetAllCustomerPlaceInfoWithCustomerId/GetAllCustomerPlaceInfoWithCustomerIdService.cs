using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;

public class GetAllCustomerPlaceInfoWithCustomerIdService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor)
    : IGetAllCustomerPlaceInfoWithCustomerIdService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private Task<bool> IsExistCustomerAsync(Guid? customerId)
    {
        return _context.Users.Where(x => x.CreatorId != null).AnyAsync(u => u.Id == customerId);
    }
    public async Task<ResultDto<List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto>>> GetAllCustomerPlaceInfoWithCustomerIdAsync(RequestGetAllCustomerPlaceInfoWithCustomerIdDto request)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var resultDto = new ResultDto<List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto>>();
        if (!await IsExistCustomerAsync(request.CustomerId))
        {
            resultDto.Message = "Customer not found in system";
            return resultDto;
        }
        var result = await _context.CustomerPlaceInfo
            .OrderByDescending(o => o.InsertDateTime)
            .Include(c => c.UserInfo)
            .Include(cpic => cpic.CustomerPlaceInfoClasses)
            .Include(cpig => cpig.CustomerPlaceInfoGuilds)
            .Include(c => c.CompanyInfo)
            .Include(x => x.CustomerPlaceInvoiceDrafts)
            .Where(u => u.UserInfoId == request.CustomerId)
            .Select(item => new ResultGetAllCustomerPlaceInfoWithCustomerIdDto()
            {
                CustomerPlaceInfoId = item.ID,
                Name = item.Name,
                GuildTitle = item.CustomerPlaceInfoGuilds
                    .First().Guild.GuildsTranslates.Where(gt => gt.LanguageId == userLanguageId)
                    .Select(gt => gt.Name).FirstOrDefault() ?? item.CustomerPlaceInfoGuilds.First().Guild.Name,
                PersonnelCount = item.CustomerPlaceInfoOtherCallNumberses.Count,
                SocialCount = item.CustomerPlaceInfoSocialNumber.Count,
                PhotoCount = item.CustomerPlaceMedias.Select(x => x.Media).Count(x => x.ContentType.StartsWith("/image")),
                VideoCount = item.CustomerPlaceMedias.Select(x => x.Media).Count(x => x.ContentType.StartsWith("/video")),
                FactorCount = item.CustomerPlaceInvoiceDrafts.Count(x => x.IsConfirm),
                IsConfirm = item.Confirm
            }).ToListAsync();
        resultDto.IsSuccess = true;
        resultDto.Data = result;
        resultDto.Message = ConstantKeys.ListMessageCorrectly;
        return resultDto;


    }
}