using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;

public interface IDeleteSupplierCircularService
{
    Task<ResultDto> DeleteSupplierCircular(DeleteSupplierCircularFrm request);
}
