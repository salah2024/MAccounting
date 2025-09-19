using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;

public interface IGetSupplierCircularWithIdService
{
    Task<ResultDto<ResultGetSupplierCircularWithIdDto>> GetSupplierCircularWithId(RequestGetSupplierCircularWithIdDto request);
}
