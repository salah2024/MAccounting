using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Dtos;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;

/// <summary>
/// گرفتن دیتا برای فروش روزانه ویزیتور
/// </summary>
public interface IGetVisitorDailySalesService
{
    Task<GetDataForVisitorDailySalesDto> ExecuteAsync(RequestGetVisitorDailySalesDto request);
}
