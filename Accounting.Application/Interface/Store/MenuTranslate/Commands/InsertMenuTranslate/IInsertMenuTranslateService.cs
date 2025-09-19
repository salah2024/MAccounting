using Accounting.Application.Services.ProductSection.MenuTranslate.Commands.InsertMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.InsertMenuTranslate;

public interface IInsertMenuTranslateService
{
    ResultDto<ResultInsertMenuTranslateDto> InsertMenuTranslate(NewMenuTranslateFrm reqFrm);
}