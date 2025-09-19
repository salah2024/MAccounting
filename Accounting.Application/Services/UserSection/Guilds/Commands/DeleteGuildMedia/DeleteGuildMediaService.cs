using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Commands.DeleteGuildMedia;
using Accounting.Application.Services.UserSection.Guilds.Commands.DeleteGuildMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Guild.Commands.DeleteGuildMedia;

public class DeleteGuildMediaService: IDeleteGuildMediaService
{
    private readonly IDataBaseContext _context;

    public DeleteGuildMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteGuildMedia(RequestDeleteGuildMediaDto request)
    {
        var result = _context.GuildMedias.Include(x => x.Media)
            .FirstOrDefault(a => a.ID == request.GuildMediaId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            DeleteFizicalFiles(result.Media.FilePath, result.Media.FileName);
            if (result.Media.ContentType.ToLower() == "image/jpeg" || result.Media.ContentType.ToLower() == "image/bmp"
                                                                   || result.Media.ContentType.ToLower() == "image/png")
            {
                DeleteFizicalFiles(result.Media.FilePath + "/thumb", result.Media.FileName);
            }
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
    private void DeleteFizicalFiles(string DirectoryName, string FileName)
    {
        DirectoryInfo di = new DirectoryInfo(DirectoryName);
        foreach (FileInfo fi in di.GetFiles())
        {
            if (fi.Name == FileName)
            {
                fi.Delete();
            }
        }
    }
}