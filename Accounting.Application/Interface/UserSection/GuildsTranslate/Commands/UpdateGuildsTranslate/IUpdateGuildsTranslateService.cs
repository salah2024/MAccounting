using Accounting.Application.Services.UserSection.GuildsTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.UpdateGuildsTranslate;

public interface IUpdateGuildsTranslateService
{
    ResultDto UpdateGuildsTranslate(UpdateGuildsTranslateFrm reqFrm);
}