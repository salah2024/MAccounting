using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Reflection;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.CustomerPlaceMedia;

public class InsertCustomerPlaceMediaIraqService : IInsertCustomerPlaceMediaIraqService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertCustomerPlaceMediaIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private void uploadFiles(IFormFile Item, string DirectoryName, string FileName)
    {
        var contentType = Item.ContentType == null ? "image/jpg" : Item.ContentType;
        string FilePath = Path.Combine(DirectoryName);
        if (!Directory.Exists(FilePath))
            Directory.CreateDirectory(FilePath);
        var fileName = FileName;
        var filePath = Path.Combine(FilePath, fileName);
        using (FileStream fs = File.Create(filePath))
        {
            Item.CopyTo(fs);
            if (contentType.ToLower() == "image/jpeg" || contentType.ToLower() == "image/bmp"
                                                      || contentType.ToLower() == "image/png")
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

    public ResultDto InsertCustomerPlaceMediaIraq(NewCustomerPlaceMediaIraqFrm request)
    {
        int intFileNum = 0;
        List<int> intFiles = new List<int>();
        try
        {
            List<clsCustomerPlaceMedia> lstCustomerPlaceMedia = _context.CustomerPlaceMedias
                .Where(x => x.CustomerPlaceId == request.CustomerPlaceId).OrderBy(x => x.Order).ToList();
            if (lstCustomerPlaceMedia != null)
            {
                intFileNum = lstCustomerPlaceMedia.Count + 1;
            }
            string DirectoryName = "Medias/CustomerPlace";

            int Order = lstCustomerPlaceMedia.Count != 0 ? lstCustomerPlaceMedia.LastOrDefault().Order + 1 : 1;
            for (int i = 0; i < request.File.Count; i++)
            {
                uploadFiles(request.File[i], DirectoryName, intFileNum.ToString() + "_" + request.CustomerPlaceId + "_" + request.File[i].FileName);
                clsCustomerPlaceMedia customerPlaceMedia = new clsCustomerPlaceMedia()
                {
                    Media = new clsMedia()
                    {
                        FilePath = DirectoryName,
                        FileName = intFileNum.ToString() + "_" + request.CustomerPlaceId + "_" + request.File[i].FileName,
                        ContentType = request.File[i].ContentType == null ? "image/jpg" : request.File[i].ContentType,
                        FileLength = request.File[i].Length.ToString(),
                        MediaTypeId = request.MediaTypeId,
                        Description = request.Description,
                    },
                    CustomerPlaceId = request.CustomerPlaceId,
                    Order = Order++
                };
                _context.CustomerPlaceMedias.Add(customerPlaceMedia);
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
                DeleteFizicalFiles("Medias/CustomerPlace", intFiles[i].ToString() + "_" + request.CustomerPlaceId + "_" + request.File[i].FileName);
                DeleteFizicalFiles("Medias/CustomerPlace/thumb", intFiles[i].ToString() + "_" + request.CustomerPlaceId + "_" + request.File[i].FileName);
            }

            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}