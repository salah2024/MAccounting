using Accounting.Application.Services.Store.ProductModelOff.Queries.GetValueTypeForProductModelOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.ProductModel.Queries.GetValueTypeForProductModelOff;

public interface IGetValueTypeForProductModelOffService
{
    ResultDto<List<ResultValueTypeForProductModelOffDto>> GetValueTypeForProductModelOff(string LangId);
}