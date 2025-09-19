using Accounting.Application.Services.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;

public interface IDeleteProductTranslateService
{
    ResultDto DeleteProductTranslate(RequestDeleteProductTranslateDto request);
}