using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.UpdateSubPropertyTranslate;

public interface IUpdateSubPropertyTranslateService
{
    ResultDto UpdateSubPropertyTranslate(UpdateSubPropertyTranslateFrm reqFrm);
}