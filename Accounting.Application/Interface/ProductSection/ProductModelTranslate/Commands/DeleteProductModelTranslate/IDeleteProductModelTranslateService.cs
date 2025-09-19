using Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;

public interface IDeleteProductModelTranslateService
{
    ResultDto DeleteProductModelTranslate(RequestDeleteProductModelTranslateDto request);
}