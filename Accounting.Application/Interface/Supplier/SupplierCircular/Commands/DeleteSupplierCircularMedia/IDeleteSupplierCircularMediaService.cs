using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;

public interface IDeleteSupplierCircularMediaService
{
    ResultDto DeleteSupplierCircularMedia(RequestDeleteSupplierCircularDto request);
}
