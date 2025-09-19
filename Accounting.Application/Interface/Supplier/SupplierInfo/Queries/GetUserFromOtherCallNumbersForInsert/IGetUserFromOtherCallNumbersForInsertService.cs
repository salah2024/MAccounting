using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;

public interface IGetUserFromOtherCallNumbersForInsertService
{
    Task<ResultDto<List<ResultGetUserFromOtherCallNumbersForInsertDto>>> GetUserFromOtherCallNumbersForInsert(RequestGetUserFromOtherCallNumbersForInsertDto request);
}
