using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.UpdateBaseInfoTypeTranslate;

public interface IUpdateBaseInfoTypeTranslateService
{
    ResultDto UpdateBaseInfoTypeTranslate(UpdateBaseInfoTypeTranslateFrm reqFrm);
}