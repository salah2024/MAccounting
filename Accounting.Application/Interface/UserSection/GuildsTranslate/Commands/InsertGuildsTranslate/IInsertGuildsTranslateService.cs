using Accounting.Application.Services.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;

public interface IInsertGuildsTranslateService
{
    ResultDto<ResultInsertGuildsTranslateDto> InsertGuildsTranslate(NewGuildsTranslateFrm reqFrm);
}