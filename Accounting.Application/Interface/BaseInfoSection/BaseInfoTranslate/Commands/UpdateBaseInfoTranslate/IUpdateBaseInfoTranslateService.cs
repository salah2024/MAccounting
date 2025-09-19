using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.UpdateBaseInfoTranslate;

public interface IUpdateBaseInfoTranslateService
{
    ResultDto UpdateBaseInfoTranslate(UpdateBaseInfoTranslateFrm reqFrm);
}