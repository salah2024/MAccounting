using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;

public interface IGetAllSupplierForSCService
{
    Task<ResultDto<List<ResultGetAllSupplierForSCDto>>> GetAllSupplierForSC();
}
