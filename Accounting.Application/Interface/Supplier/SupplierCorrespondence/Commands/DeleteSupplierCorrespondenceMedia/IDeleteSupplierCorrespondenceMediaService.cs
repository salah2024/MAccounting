using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;

public interface IDeleteSupplierCorrespondenceMediaService
{
    ResultDto DeleteSupplierCorrespondenceMedia(RequestDeleteSupplierCorrespondenceDto request);
}
