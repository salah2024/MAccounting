using System.Drawing.Drawing2D;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
//using Accounting.Application.Interface.Application.CustomerPlaceMedia.Commands.Insert;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Commands.Upsert;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Accounting.Domain.Entities.Media;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NReco.VideoInfo;

namespace Accounting.Application.Services.Application.CustomerPlaceMedia.Commands.Upsert;

public class UpsertCustomerPlaceMediaService: IUpsertCustomerPlaceMediaService
{
    private IDataBaseContext _context;
    private DateTime _now;
     private bool IsPhoto;
     //private string domainName = "https://myaccountdata.kardanico.ir/";
    //private string domainName = "http://localhost:7129/";
    public UpsertCustomerPlaceMediaService(IDataBaseContext context, IDateTimeService now)
    {
        _context = context;
        _now = now.GetDateTimeNow();//DateTime.Now;
    }
    #region PrivateFunction
        private void uploadImage(IFormFile Item, string DirectoryName, string FileName)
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
        private bool uploadVideo(IFormFile Item, string DirectoryName, string FileName)
        {
            var contentType = Item.ContentType == null ? "Video/mp4" : Item.ContentType;
            string FilePath = Path.Combine(DirectoryName);

            if (!Directory.Exists(FilePath))
                Directory.CreateDirectory(FilePath);
            var fileName = FileName;

            /*var durationInSeconds = GetVideoDuration(@"Medias/CustomerPlace/Video/" + fileName);
            if (durationInSeconds > 10)
            {
                return false;
            }*/
            var filePath = Path.Combine(FilePath, fileName);

            using (FileStream fs = File.Create(filePath))
            {
                Item.CopyTo(fs);
            }
            return true;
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
        static double GetVideoDuration(string filePath)
        {
            var ffProbe = new FFProbe();
            var mediaInfo = ffProbe.GetMediaInfo(filePath);
            return mediaInfo.Duration.TotalSeconds;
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
        private (int fileNumber, int order) CountCustomerPlaceMedia(Guid customerPlaceId)
        {
            int intFileNumber = 0;
            List<clsCustomerPlaceMedia> mediaCount = _context.CustomerPlaceMedias
                .Where(x => x.CustomerPlaceId == customerPlaceId).OrderBy(x => x.Order).ToList();
            if (mediaCount != null)
            {
                intFileNumber = mediaCount.Count + 1;
            }
            int order = mediaCount.Count != 0
                ? mediaCount.LastOrDefault().Order + 1
                : 1;
            return (intFileNumber, order);
        }
        private clsCustomerPlaceMedia InsertToClsCustomerPlaceMedia(InsertCustomerPlaceMediaFrm request, string directoryName, int fileNumber, int order, string mediaType)
        {
        
        clsCustomerPlaceMedia customerPlaceMedia = new clsCustomerPlaceMedia()
            {
                ID = request.id,
                CustomerPlaceId = request.customerPlaceInfoId,
                Media = new clsMedia()
                {
                    MediaTypeId = request.mediaTypeId,
                    //FileName = fileNumber.ToString() + "_" + request.customerPlaceInfoId + "_" + request.file.FileName,
                    FileName = request.fileName,
                    DownloadUrl =  directoryName + "/" + request.fileName + "." + request.extension,
                    FilePath = directoryName,
                    Extension = request.extension,
                    LocalPath = request.localPath,
                    ContentType = request.file.ContentType == null ? mediaType : request.file.ContentType,
                    FileLength = request.file.Length.ToString(),
                    Description = String.Empty,
                    InsertDateTime = _now
                },
                InsertDateTime = _now,
               
            };
            return customerPlaceMedia;
        }
        private clsCustomerPlaceMedia UpdateClsCustomerPlaceMedia(InsertCustomerPlaceMediaFrm request, string directoryName)
        {
            var getCustomerPlaceMedia = _context.CustomerPlaceMedias
                .Include(x => x.Media)
                .FirstOrDefault(c => c.ID == request.id);
            getCustomerPlaceMedia.Media.FileName = request.fileName;
            getCustomerPlaceMedia.Media.Extension = request.extension;
            bool isDelete;
            bool.TryParse(request.isDeleted, out isDelete);
            getCustomerPlaceMedia.IsDeleted = isDelete;
            getCustomerPlaceMedia.Media.IsDeleted = isDelete;
            getCustomerPlaceMedia.Media.LocalPath = request.localPath;
            getCustomerPlaceMedia.UpdateDateTime = _now;
            getCustomerPlaceMedia.Media.UpdateDateTime = _now;
            if (!isDelete)
            {
                getCustomerPlaceMedia.UpdateDateTime = _now;
                getCustomerPlaceMedia.Media.UpdateDateTime = _now;
            }
            if (isDelete)
            {
                getCustomerPlaceMedia.RemoveDateTime = _now;
                getCustomerPlaceMedia.Media.RemoveDateTime = _now;
            }
            return getCustomerPlaceMedia;
        }
        private MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto> UpsertPhoto(InsertCustomerPlaceMediaFrm request, bool isExistMedia)
        {
            
        var resultDto = new MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto>();
            var resFileNumberAndOrder = CountCustomerPlaceMedia(request.customerPlaceInfoId);
            string DirectoryName = "Medias/App/CustomerPlace";
            
            if (!isExistMedia)
            {
                //*****List<int> intFiles = new List<int>();
                if (request.file == null)
                {
                    resultDto.Message = "File Is Empty";
                    return resultDto;
                }
                var fileNumber = resFileNumberAndOrder.fileNumber;
                    //uploadImage(request.file, DirectoryName, fileNumber.ToString() + "_" + request.customerPlaceInfoId + "_" + request.file.FileName);
                    uploadImage(request.file, DirectoryName, request.fileName+request.extension);
                    clsCustomerPlaceMedia customerPlaceMedia = InsertToClsCustomerPlaceMedia(request, DirectoryName, resFileNumberAndOrder.fileNumber, resFileNumberAndOrder.order,"image/jpeg");
                    customerPlaceMedia.Media.DownloadUrl =  DirectoryName + "/" + customerPlaceMedia.Media.FileName +  customerPlaceMedia.Media.Extension;
                    _context.CustomerPlaceMedias.Add(customerPlaceMedia);
                
                _context.SaveChanges();
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.InsertDoneSuccessfully;
                var getCustomerPlaceMediaAfterInsert = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                    .Include(x => x.Media).FirstOrDefault();
                resultDto.Data = new ResultUpsertCustomerPlaceMediaDto()
                {
                    Id = getCustomerPlaceMediaAfterInsert.ID,
                    CustomerPlaceInfoId = getCustomerPlaceMediaAfterInsert.CustomerPlaceId,
                    MediaTypeId = getCustomerPlaceMediaAfterInsert.Media.MediaTypeId,
                    DownloadUrl = getCustomerPlaceMediaAfterInsert.Media.DownloadUrl,
                    LocalPath = getCustomerPlaceMediaAfterInsert.Media.LocalPath,
                    FileName = getCustomerPlaceMediaAfterInsert.Media.FileName,
                    Extension = getCustomerPlaceMediaAfterInsert.Media.Extension,
                    InsertDate = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterInsert.InsertDateTime),
                    UpdateTime = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterInsert.UpdateDateTime),
                    IsDeleted = getCustomerPlaceMediaAfterInsert.IsDeleted
                };
            }
            else
            {
            var getDataPlaceMedia = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                .Include(x => x.Media).FirstOrDefault();
            var oFN = getDataPlaceMedia.Media.FileName;
            clsCustomerPlaceMedia getCustomerPlaceMediaAfterUpdate;
                clsCustomerPlaceMedia customerPlaceMedia = UpdateClsCustomerPlaceMedia(request, DirectoryName);
                customerPlaceMedia.Media.DownloadUrl =  DirectoryName + "/" + customerPlaceMedia.Media.FileName + customerPlaceMedia.Media.Extension;
                _context.SaveChanges();
                if (request.isDeleted.ToLower() == "true")
                {
                    getCustomerPlaceMediaAfterUpdate = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                        .Include(x => x.Media).IgnoreQueryFilters().FirstOrDefault();
                    DeleteFizicalFiles(getCustomerPlaceMediaAfterUpdate.Media.FilePath,
                        getCustomerPlaceMediaAfterUpdate.Media.FileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                    DeleteFizicalFiles(getCustomerPlaceMediaAfterUpdate.Media.FilePath+"/thumb",
                        getCustomerPlaceMediaAfterUpdate.Media.FileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                }
                else
                {
                    getCustomerPlaceMediaAfterUpdate = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                        .Include(x => x.Media).FirstOrDefault();
                    string directoryPath = getCustomerPlaceMediaAfterUpdate.Media.FilePath;
                    string directoryPathThumb = getCustomerPlaceMediaAfterUpdate.Media.FilePath + "/" + "thumb";
                    string oldFileName = oFN;
                    string newFileName = getCustomerPlaceMediaAfterUpdate.Media.FileName;
                    string currentPath = Path.Combine(directoryPath, oldFileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                    string currentPathThumb = Path.Combine(directoryPathThumb, oldFileName + getCustomerPlaceMediaAfterUpdate.Media.Extension);
                    string newPath = Path.Combine(directoryPath, newFileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                    string newPathThumb = Path.Combine(directoryPathThumb, newFileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                    if (File.Exists(currentPath))
                    {
                        File.Move(currentPath, newPath);
                    }
                    if (File.Exists(currentPathThumb))
                    {
                        File.Move(currentPathThumb, newPathThumb);
                    }


                }
               
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.UpdateDoneSuccessfully;
                resultDto.Data = new ResultUpsertCustomerPlaceMediaDto()
                {
                    Id = getCustomerPlaceMediaAfterUpdate.ID,
                    CustomerPlaceInfoId = getCustomerPlaceMediaAfterUpdate.CustomerPlaceId,
                    MediaTypeId = getCustomerPlaceMediaAfterUpdate.Media.MediaTypeId,
                    DownloadUrl = getCustomerPlaceMediaAfterUpdate.Media.DownloadUrl,
                    LocalPath = getCustomerPlaceMediaAfterUpdate.Media.LocalPath,
                    FileName = getCustomerPlaceMediaAfterUpdate.Media.FileName,
                    Extension = getCustomerPlaceMediaAfterUpdate.Media.Extension,
                    InsertDate = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterUpdate.InsertDateTime),
                    UpdateTime = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterUpdate.UpdateDateTime),
                    IsDeleted = getCustomerPlaceMediaAfterUpdate.IsDeleted
                };
            }
            return resultDto;

        }
        private MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto> UpsertVideo(InsertCustomerPlaceMediaFrm request, bool isExistMedia)
        {
            var resultDto = new MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto>();
            var resFileNumberAndOrder = CountCustomerPlaceMedia(request.customerPlaceInfoId);
            string DirectoryName = "Medias/App/CustomerPlace/Video";
            if (!isExistMedia)
            {
                if (request.file == null)
                {
                    resultDto.Message = "File Is Empty";
                    return resultDto;
                }
                var fileNumber = resFileNumberAndOrder.fileNumber;
                uploadVideo(request.file, DirectoryName, request.fileName + request.extension);
                clsCustomerPlaceMedia customerPlaceMedia = InsertToClsCustomerPlaceMedia(request, DirectoryName, resFileNumberAndOrder.fileNumber, resFileNumberAndOrder.order, "Video/mp4");
                customerPlaceMedia.Media.DownloadUrl =  DirectoryName + "/" + customerPlaceMedia.Media.FileName + customerPlaceMedia.Media.Extension;
                _context.CustomerPlaceMedias.Add(customerPlaceMedia);
                _context.SaveChanges();
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.InsertDoneSuccessfully;
                var getCustomerPlaceMediaAfterInsert = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                    .Include(x => x.Media).FirstOrDefault();
                resultDto.Data = new ResultUpsertCustomerPlaceMediaDto()
                {
                    Id = getCustomerPlaceMediaAfterInsert.ID,
                    CustomerPlaceInfoId = getCustomerPlaceMediaAfterInsert.CustomerPlaceId,
                    MediaTypeId = getCustomerPlaceMediaAfterInsert.Media.MediaTypeId,
                    DownloadUrl = getCustomerPlaceMediaAfterInsert.Media.DownloadUrl,
                    LocalPath = getCustomerPlaceMediaAfterInsert.Media.LocalPath,
                    FileName = getCustomerPlaceMediaAfterInsert.Media.FileName,
                    Extension = getCustomerPlaceMediaAfterInsert.Media.Extension,
                    InsertDate = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterInsert.InsertDateTime),
                    UpdateTime = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterInsert.UpdateDateTime),
                    IsDeleted = getCustomerPlaceMediaAfterInsert.IsDeleted
                };
            }
            else
            {
                var getDataPlaceMedia = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                    .Include(x => x.Media).FirstOrDefault();
                var oldFN = getDataPlaceMedia.Media.FileName;
            clsCustomerPlaceMedia getCustomerPlaceMediaAfterUpdate;
                clsCustomerPlaceMedia customerPlaceMedia = UpdateClsCustomerPlaceMedia(request, DirectoryName);
                customerPlaceMedia.Media.DownloadUrl =  DirectoryName + "/" + customerPlaceMedia.Media.FileName + customerPlaceMedia.Media.Extension;

            _context.SaveChanges();
                if (request.isDeleted.ToLower() == "true")
                {
                    getCustomerPlaceMediaAfterUpdate = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                        .Include(x => x.Media).IgnoreQueryFilters().FirstOrDefault();
                DeleteFizicalFiles(getCustomerPlaceMediaAfterUpdate.Media.FilePath,
                    getCustomerPlaceMediaAfterUpdate.Media.FileName + getCustomerPlaceMediaAfterUpdate.Media.Extension);
                }
                else
                {
                    getCustomerPlaceMediaAfterUpdate = _context.CustomerPlaceMedias.Where(c => c.ID == request.id)
                        .Include(x => x.Media).FirstOrDefault();
                    string directoryPath = getCustomerPlaceMediaAfterUpdate.Media.FilePath;
                    string oldFileName = oldFN;
                    string newFileName = getCustomerPlaceMediaAfterUpdate.Media.FileName;
                    string currentPath = Path.Combine(directoryPath, oldFileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                    string newPath = Path.Combine(directoryPath, newFileName +  getCustomerPlaceMediaAfterUpdate.Media.Extension);
                   
                    if (File.Exists(currentPath))
                    {
                        File.Move(currentPath, newPath);
                    }
                  
                }
                
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.UpdateDoneSuccessfully;
                resultDto.Data = new ResultUpsertCustomerPlaceMediaDto()
                {
                    Id = getCustomerPlaceMediaAfterUpdate.ID,
                    CustomerPlaceInfoId = getCustomerPlaceMediaAfterUpdate.CustomerPlaceId,
                    MediaTypeId = getCustomerPlaceMediaAfterUpdate.Media.MediaTypeId,
                    DownloadUrl = getCustomerPlaceMediaAfterUpdate.Media.DownloadUrl,
                    LocalPath = getCustomerPlaceMediaAfterUpdate.Media.LocalPath,
                    FileName = getCustomerPlaceMediaAfterUpdate.Media.FileName,
                    Extension = getCustomerPlaceMediaAfterUpdate.Media.Extension,
                    InsertDate = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterUpdate.InsertDateTime),
                    UpdateTime = FunctionPublic.ConvertToPersianDate(getCustomerPlaceMediaAfterUpdate.UpdateDateTime),
                    IsDeleted = getCustomerPlaceMediaAfterUpdate.IsDeleted
                };
            }
            return resultDto;

        }
    #endregion
    public MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto> UpsertCustomerPlaceMedia(InsertCustomerPlaceMediaFrm reqFrm)
    {
        var mediaType = _context.BaseInfos.FirstOrDefault(b => b.ID == reqFrm.mediaTypeId).Name;
        var resultDto = new MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto>();
        var getMedia = _context.CustomerPlaceMedias.IgnoreQueryFilters().FirstOrDefault(c => c.ID == reqFrm.id);
        if (getMedia == null)
        {
            resultDto = mediaType == "Photo" ? UpsertPhoto(reqFrm, false) : UpsertVideo(reqFrm, false);
        }
        else if(getMedia != null && !getMedia.IsDeleted)
        {
            resultDto = mediaType == "Photo" ? UpsertPhoto(reqFrm, true) : UpsertVideo(reqFrm, true);
        }
        else
        {
            resultDto.Message = "This media is deleted";
        }
        return resultDto;

    }

   
}