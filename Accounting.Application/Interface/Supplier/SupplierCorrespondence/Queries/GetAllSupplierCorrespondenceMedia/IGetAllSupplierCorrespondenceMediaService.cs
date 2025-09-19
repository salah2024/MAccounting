using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;

public interface IGetAllSupplierCorrespondenceMediaService
{
    Task<ResultDto<List<ResultGetAllSupplierCorrespondenceMediaDto>>> GetAllSupplierCorrespondenceMedia(RequestGetAllSupplierCorrespondenceMediaDto request);
}
