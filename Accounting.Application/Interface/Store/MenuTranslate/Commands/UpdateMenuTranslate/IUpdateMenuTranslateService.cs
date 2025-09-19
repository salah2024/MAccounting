using Accounting.Application.Services.ProductSection.MenuTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.UpdateMenuTranslate;

public interface IUpdateMenuTranslateService
{
    ResultDto UpdateMenuTranslate(UpdateMenuTranslateFrm reqFrm);
}