using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;

public interface IGetAllSupplierCorrespondenceService
{
    Task<ResultDto<List<ResultGetAllSupplierCorrespondenceDto>>> GetAllSupplierCorrespondence(RequestGetAllSupplierCorrespondenceFrm request);
}
