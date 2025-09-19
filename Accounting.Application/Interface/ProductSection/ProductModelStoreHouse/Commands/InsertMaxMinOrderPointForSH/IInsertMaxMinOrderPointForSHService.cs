using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms.InsertMaxMinOrderPointForSH;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertMaxMinOrderPointForSH;

public interface IInsertMaxMinOrderPointForSHService
{
    ResultDto InsertMaxMinOrderPointForSH(InsertMaxMinOrderPointForSHFrm reqFrm, ResultGetTokenDto resultGetTokenDto);
}