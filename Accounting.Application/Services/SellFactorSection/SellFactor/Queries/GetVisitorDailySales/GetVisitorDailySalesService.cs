using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Dtos;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.SellFactor;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;

public class GetVisitorDailySalesService(
    IDataBaseContext context,
    IMapper mapper,
    IHttpContextAccessor httpContextAccessor) : IGetVisitorDailySalesService
{
    private readonly IDataBaseContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<GetDataForVisitorDailySalesDto> ExecuteAsync(RequestGetVisitorDailySalesDto request)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        // کوئری
        var query = _context.SellFactors
            .Include(x => x.ProductModelSellFactors)
            .Where(x => x.VisitorId == request.VisitorId)
            .Where(x => x.Confirm == true);

        // تاریخ شروع
        if (request.BeginDate != null)
        {
            var beginDate = request.BeginDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(x => x.InsertDateTime >= beginDate);
        }

        // تاریخ پایان
        if (request.EndDate != null)
        {
            var endDate = request.EndDate.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(x => x.InsertDateTime <= endDate);
        }

        // گزارش برای کدام مسیر نمایش داده شود
        if (request.RouteId != null)
        {
            query = query.Where(x => x.CustomerPlaceInfo.RouteId == request.RouteId
                                     || x.CustomerPlaceInfo.Route.AreaId == request.RouteId
                                     || x.CustomerPlaceInfo.Route.Area.ProvinceCityId == request.RouteId
                                     || x.CustomerPlaceInfo.Route.Area.ProvinceCity.ParentId == request.RouteId
                                     || x.CustomerPlaceInfo.Route.Area.ProvinceCity.Parent.ParentId == request.RouteId);
        }

        // صفحه بندی
        var paginationResult = await query.OrderByDescending(x => x.InsertDateTime).GenericPaginationAsync(request.Pagination);

        // فاکتور ها به صورت صفحه بندی
        var factors = await paginationResult.Query
            .ProjectTo<GetFactorForVisitorDailySalesDto>(configuration: _mapper.ConfigurationProvider, new { userLanguageId }).ToListAsync();

        return new GetDataForVisitorDailySalesDto
        {
            // قیمت کل فاکتور ها ازصفحه اول تا آخر
            FactorTotalPrice = (decimal)(await query.SumAsync(x => x.AllPrice))!,
            // تعداد کل فاکتور ها از صفحه اول تا آخر
            FactorCount = paginationResult.ItemsCount,
            // تعداد کل سطر فاکتور ها از صفحه اول تا آخر
            FactorRowCount = await query.SelectMany(x => x.ProductModelSellFactors).CountAsync(),
            // تعداد اقلام کل فاکتور ها از صفحه اول تا آخر
            FactorItemCount = await query.SumAsync(x => x.AllCount),
            // لیست فاکتور ها به صورت صفحه بندی
            Factors = factors
        };
    }
}