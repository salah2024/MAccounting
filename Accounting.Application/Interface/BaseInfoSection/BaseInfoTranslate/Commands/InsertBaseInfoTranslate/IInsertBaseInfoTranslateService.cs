using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;

public interface IInsertBaseInfoTranslateService
{
    ResultDto<ResultInsertBaseInfoTranslateDto> InsertBaseInfoTranslate(NewBaseInfoTranslateFrm reqFrm);
}