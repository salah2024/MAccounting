using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomersWithVisitorId;

public interface IGetAllCustomersWithVisitorIdService
{
    /// <summary>
    /// گرفتن همه ویزیتور ها
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<List<ResultGetAllCustomersWithVisitorIdDto>>> GetAllCustomersWithVisitorIdAsync(RequestGetAllCustomersWithVisitorIdDto request);
}