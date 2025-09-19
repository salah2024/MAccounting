using Accounting.Application.Services.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;

public interface IDeleteSupplierInfoService
{
    Task<ResultDto> DeleteSupplierInfo(RequestDeleteSupplierInfoDto request);
}
