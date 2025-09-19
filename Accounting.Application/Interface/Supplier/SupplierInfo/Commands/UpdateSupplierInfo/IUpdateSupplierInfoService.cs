using Accounting.Application.Services.Supplier.SupplierInfo.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierInfo.Commands.UpdateSupplierInfo;

public interface IUpdateSupplierInfoService
{
    Task<ResultDto> UpdateSupplierInfo(UpdateSupplierInfoFrm request);
}
