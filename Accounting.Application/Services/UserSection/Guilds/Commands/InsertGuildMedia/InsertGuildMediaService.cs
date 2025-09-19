using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Commands.InsertGuildMedia;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Accounting.Application.Services.UserSection.Guild.Commands.InsertGuildMedia;

public class InsertGuildMediaService : IInsertGuildMediaService
{
    private readonly IDataBaseContext _context;

    public InsertGuildMediaService(IDataBaseContext context)
    {
        _context = context;
    }

    private void uploadFiles(IFormFile Item, string DirectoryName, string FileName)
    {
        string FilePath = Path.Combine(DirectoryName);
        if (!Directory.Exists(FilePath))
            Directory.CreateDirectory(FilePath);
        var fileName = FileName;
        var filePath = Path.Combine(FilePath, fileName);
        using (FileStream fs = File.Create(filePath))
        {
            Item.CopyTo(fs);
            if (Item.ContentType.ToLower() == "image/jpeg" || Item.ContentType.ToLower() == "image/bmp"
                                                           || Item.ContentType.ToLower() == "image/png")
            {
                ResizeImageToThumbnail(fs, DirectoryName, fileName);
            }
        }
    }
    public void ResizeImageToThumbnail(Stream imageStream, string DirectoryName, string FileName)
    {
        var image = Image.FromStream(imageStream);
        var newWidth = (int)(image.Width * 0.2);
        var newHeight = (int)(image.Height * 0.2);
        var thumbnailBitmap = new Bitmap(newWidth, newHeight);

        var thumbnailGraph = Graphics.FromImage(thumbnailBitmap);
        thumbnailGraph.CompositingQuality = CompositingQuality.HighQuality;
        thumbnailGraph.SmoothingMode = SmoothingMode.HighQuality;
        thumbnailGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;

        var imageRectangle = new Rectangle(0, 0, newWidth, newHeight);
        thumbnailGraph.DrawImage(image, imageRectangle);

        thumbnailBitmap.Save(DirectoryName + "/thumb/" + FileName, image.RawFormat);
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

    public ResultDto InsertGuildMedia(NewGuildMediaFrm request)
    {
        int intFileNum = 0;
        List<int> intFiles = new List<int>();
        List<clsGuildMedia> lstGuildMedia = _context.GuildMedias
            .Where(x => x.GuildId == request.GuildId).OrderBy(x => x.Order).ToList();
        if (lstGuildMedia != null)
        {
            intFileNum = lstGuildMedia.Count + 1;
        }
        string DirectoryName = "Medias/Guild";

        int Order = lstGuildMedia.Count != 0 ? lstGuildMedia.LastOrDefault().Order + 1 : 1;
        for (int i = 0; i < request.File.Count; i++)
        {
            uploadFiles(request.File[i], DirectoryName, intFileNum.ToString() + "_" + request.GuildId + "_" + request.File[i].FileName);
            clsGuildMedia GuildMedia = new clsGuildMedia()
            {
                Media = new clsMedia()
                {
                    FilePath = DirectoryName,
                    FileName = intFileNum.ToString() + "_" + request.GuildId + "_" + request.File[i].FileName,
                    ContentType = request.File[i].ContentType,
                    FileLength = request.File[i].Length.ToString(),
                    MediaTypeId = request.MediaType,
                    Description = request.Description,
                },
                GuildId = request.GuildId,
                Order = Order++
            };
            _context.GuildMedias.Add(GuildMedia);
            intFiles.Add(intFileNum);
            intFileNum++;
        }
        _context.SaveChanges();
        return new ResultDto()
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully //"insert was done correctly",//درج بدرستی صورت گرفت
        };
    }
}