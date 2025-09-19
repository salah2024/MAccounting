using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;

public interface IGetSupplierInfoWithUserInfoIdService
{
    Task<ResultDto<ResultGetSupplierInfoWithUserInfoIdDto>> GetSupplierInfoWithUserInfoId(RequestGetSupplierInfoWithUserInfoIdDto request);
}
