using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;

public class DeleteGuildsTranslateService: IDeleteGuildsTranslateService
{
    private IDataBaseContext _context;

    public DeleteGuildsTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteGuildsTranslate(RequestDeleteGuildsTranslateDto reqFrm)
    {
        var GuildsTranslate = _context.GuildsTranslates.FirstOrDefault(g => g.ID == reqFrm.Id);
        if (GuildsTranslate != null)
        {
            GuildsTranslate.IsDeleted = true;
            GuildsTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}