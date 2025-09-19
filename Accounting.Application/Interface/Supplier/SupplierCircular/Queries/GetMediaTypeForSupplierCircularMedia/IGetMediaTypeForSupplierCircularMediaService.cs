using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;

public interface IGetMediaTypeForSupplierCircularMediaService
{
    Task<ResultDto<List<ResultMediaTypeForSupplierCircularMediaDto>>> GetMediaTypeForSupplierCircularMedia();
}
