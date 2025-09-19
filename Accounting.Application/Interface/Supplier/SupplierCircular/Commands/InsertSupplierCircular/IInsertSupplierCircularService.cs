using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertSupplierCircular;

public interface IInsertSupplierCircularService
{
    ResultDto<ResultInsertSupplierCircularDto> InsertSupplierCircular(NewSupplierCircularFrm request);
}
