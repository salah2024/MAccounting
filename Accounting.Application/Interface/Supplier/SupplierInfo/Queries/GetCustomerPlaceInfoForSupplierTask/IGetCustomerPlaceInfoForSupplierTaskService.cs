using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;

public interface IGetCustomerPlaceInfoForSupplierTaskService
{
    Task<ResultDto<List<ResultGetCustomerPlaceInfoForSupplierTaskDto>>> GetCustomerPlaceInfoForSupplierTask(RequestGetCustomerPlaceInfoForSupplierTaskDto request);
}
