using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;

public interface IDeleteBaseInfoTranslateService
{
    ResultDto DeleteBaseInfoTranslate(RequestDeleteBaseInfoTranslateDto request);
}