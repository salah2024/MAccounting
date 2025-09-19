using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;

public interface IDeleteMaxMinOrderPointForSHService
{
    ResultDto DeleteMaxMinOrderPointForSH(RequestDeleteMaxMinOrderPointForSHDto request, ResultGetTokenDto resultGetTokenDto);
}