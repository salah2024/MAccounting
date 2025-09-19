using Accounting.Application.Services.ProductSection.MenuTranslate.Commands.DeleteMenuTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.DeleteMenuTranslate;

public interface IDeleteMenuTranslateService
{
    ResultDto DeleteMenuTranslate(RequestDeleteMenuTranslateDto request);
}