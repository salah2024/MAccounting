using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUserMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.InsertUserMedia;

public class InsertUserMediaService: IInsertUserMediaService
{
    private readonly IDataBaseContext _context;

    public InsertUserMediaService(IDataBaseContext context)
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


    public ResultDto InsertUserMedia(NewUserMediaFrm request)
    {
        int intFileNum = 0;
        List<int> intFiles = new List<int>();
        UserInfoForInsertVisitorMediaDto userInfo = _context.Users.Include(x => x.UserIdentity)
            .Select(item => new UserInfoForInsertVisitorMediaDto
            {
                UserId = item.Id,
                UserName = item.UserIdentity.UserName
            }).FirstOrDefault();
        try
        {
            List<clsUserInfoMedia> lstUserInfoMedia = _context.UserInfoMedias
                .Where(x => x.UserInfoId == request.UserInfoId).OrderBy(x => x.Order).ToList();
            if (lstUserInfoMedia != null)
            {
                intFileNum = lstUserInfoMedia.Count + 1;
            }
            string DirectoryName = "Medias/User";

            int Order = lstUserInfoMedia.Count != 0 ? lstUserInfoMedia.LastOrDefault().Order + 1 : 1;
            for (int i = 0; i < request.File.Count; i++)
            {
                uploadFiles(request.File[i], DirectoryName, intFileNum.ToString() + "_" + userInfo.UserName + "_" + request.File[i].FileName);
                clsUserInfoMedia userInfoMedia = new clsUserInfoMedia()
                {
                    Media = new clsMedia()
                    {
                        FilePath = DirectoryName,
                        FileName = intFileNum.ToString() + "_" + userInfo.UserName + "_" + request.File[i].FileName,
                        ContentType = request.File[i].ContentType,
                        FileLength = request.File[i].Length.ToString(),
                        MediaTypeId = request.MediaTypeId,
                        Description=request.Description
                    },
                    UserInfoId = request.UserInfoId,
                    Order = Order++
                };
                _context.UserInfoMedias.Add(userInfoMedia);
                intFiles.Add(intFileNum);
                intFileNum++;
            }
            _context.SaveChanges();

            return new ResultDto()
            {
                IsSuccess = true,
                Message = "insert was done correctly",//درج بدرستی صورت گرفت
            };
        }
        catch (Exception ex)
        {
            for (int i = 0; i < request.File.Count; i++)
            {
                DeleteFizicalFiles("Medias/User", intFiles[i].ToString() + "_" + userInfo.UserName + "_" + request.File[i].FileName);
                DeleteFizicalFiles("Medias/User/thumb", intFiles[i].ToString() + "_" + userInfo.UserName + "_" + request.File[i].FileName);
            }

            string strMessage = "An error occurred while inserting";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}