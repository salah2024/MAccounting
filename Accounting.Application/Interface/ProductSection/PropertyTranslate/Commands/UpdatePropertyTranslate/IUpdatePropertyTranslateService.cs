using Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.UpdatePropertyTranslate;

public interface IUpdatePropertyTranslateService
{
    ResultDto UpdatePropertyTranslate(UpdatePropertyTranslateFrm reqFrm);
}