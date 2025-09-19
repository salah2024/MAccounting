using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;

public interface IDeleteSubPropertyTranslateService
{
    ResultDto DeleteSubPropertyTranslate(RequestDeleteSubPropertyTranslateDto request);
}