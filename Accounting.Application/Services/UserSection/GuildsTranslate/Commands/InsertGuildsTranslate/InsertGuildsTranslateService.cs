using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.GuildsTranslate.Forms;
using Accounting.Domain.Entities.Guilds;

namespace Accounting.Application.Services.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;

public class InsertGuildsTranslateService: IInsertGuildsTranslateService
{
    private IDataBaseContext _context;

    public InsertGuildsTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertGuildsTranslateDto> InsertGuildsTranslate(NewGuildsTranslateFrm reqFrm)
    {
        clsGuildsTranslate guildsTranslate = new clsGuildsTranslate()
        {
            GuildId = reqFrm.GuildId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.GuildsTranslates.Add(guildsTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertGuildsTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertGuildsTranslateDto()
            {
                GuildsTranslateId = guildsTranslate.ID
            }
        };
    }
}