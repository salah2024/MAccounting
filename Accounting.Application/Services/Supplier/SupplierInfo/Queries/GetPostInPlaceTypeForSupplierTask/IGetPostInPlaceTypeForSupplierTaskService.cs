using Accounting.Common.Dto;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetPostInPlaceTypeForSupplierTask;

public interface IGetPostInPlaceTypeForSupplierTaskService
{
    Task<ResultDto<List<ResultGetAllPostInPlaceTypeDto>>> GetPostInPlaceTypeForSupplierInfoTask();
}