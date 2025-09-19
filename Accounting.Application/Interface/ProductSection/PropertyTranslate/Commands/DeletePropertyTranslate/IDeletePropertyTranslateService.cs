using Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;

public interface IDeletePropertyTranslateService
{
    ResultDto DeletePropertyTranslate(RequestDeletePropertyTranslateDto request);
}