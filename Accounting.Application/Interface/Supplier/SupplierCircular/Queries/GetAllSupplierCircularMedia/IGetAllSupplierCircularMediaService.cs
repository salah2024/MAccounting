using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;

public interface IGetAllSupplierCircularMediaService
{
    Task<ResultDto<List<ResultGetAllSupplierCircularMediaDto>>> GetAllSupplierCircularMedia(RequestGetAllSupplierCircularMediaDto request);
}
