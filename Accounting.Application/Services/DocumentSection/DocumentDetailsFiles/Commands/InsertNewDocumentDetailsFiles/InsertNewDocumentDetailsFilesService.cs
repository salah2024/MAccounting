using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.InsertNewDocumentDetailsFiles;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Media;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.InsertNewDocumentDetailsFiles;

public class InsertNewDocumentDetailsFilesService : IInsertNewDocumentDetailsFilesService
{
    private readonly IDataBaseContext _context;
    private IHttpContextAccessor _httpContextAccessor;
    private readonly DateTime _now;
    private readonly Guid UserId;

    public InsertNewDocumentDetailsFilesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _now = dateTimeService.GetDateTimeNow();
        UserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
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
        //di.Delete(true);
    }

    public ResultDto<ResultAddNewDocumentDetailsFilesDto> InsertNewDocumentDetailsFiles(NewDocumentDetailsFilesFrm request)
    {
        int intFileNum = 0;
        List<int> intFiles = new List<int>();
        List<clsDocumentDetailsFilesMedia> lstDocumentDetailsFilesMedia = _context.DocumentDetailsFilesMedia
            .Where(x => x.DocumentDetailsId == request.DocumentDetailsId).OrderBy(x => x.Order).ToList();
        if (lstDocumentDetailsFilesMedia != null)
        {
            intFileNum = lstDocumentDetailsFilesMedia.Count + 1;
        }

        //clsDocumentDetailsFilesMedia LastDocumentDetailsFiles = _context.DocumentDetailsFilesMedia
        //    .Where(x => x.DocumentDetailsId == request.DocumentDetailsId).OrderByDescending(x => x.FileNum).FirstOrDefault();
        //if (LastDocumentDetailsFiles != null)
        //{
        //    intFileNum = LastDocumentDetailsFiles.FileNum;
        //}
        string DirectoryName = "Docs/DocumentDetailsDocs/" + request.DocumentId + "/" + request.DocumentDetailsId.ToString();

        clsDocumentDetails currentDocumentDetails = _context.DocumentDetailses.FirstOrDefault(x => x.ID == request.DocumentDetailsId);

        Guid mediaTypeId = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "mediatype" && x.Name.ToLower() == "photo")
            .Select(x => x.ID).FirstOrDefault();
        int Order = lstDocumentDetailsFilesMedia.Count != 0 ? lstDocumentDetailsFilesMedia.LastOrDefault().Order + 1 : 1;
        for (int i = 0; i < request.File.Count; i++)
        {
            uploadFiles(request.File[i], DirectoryName, intFileNum.ToString() + "_" + request.File[i].FileName);
            clsDocumentDetailsFilesMedia DocumentDetailsFiles = new clsDocumentDetailsFilesMedia()
            {
                Media = new clsMedia()
                {
                    FilePath = DirectoryName,
                    FileName = intFileNum.ToString() + "_" + request.File[i].FileName,
                    ContentType = request.File[i].ContentType,
                    FileLength = request.File[i].Length.ToString(),
                    MediaTypeId = mediaTypeId,
                    Description = request.Description,
                    CreatorId = UserId,
                    InsertDateTime = _now
                },
                DocumentDetailsId = request.DocumentDetailsId,
                FileNum = intFileNum,
                FileName = request.FileName,
                CreatorId = UserId,
                InsertDateTime = _now,
                DocumentDetailsReviewNumber = currentDocumentDetails.Review
            };
            _context.DocumentDetailsFilesMedia.Add(DocumentDetailsFiles);
            intFiles.Add(intFileNum);
            intFileNum++;
        }
        //int itemCount = 0;
        //foreach (var item in request.Files)
        //{
        //    itemCount++;
        //    string DirectoryName = "Docs/DocumentDetailsDocs/" + request.DocumentId + "/" + DDId.ToString();
        //    uploadFiles(item, DirectoryName, itemCount.ToString() + "_" + item.FileName);
        //    clsDocumentDetailsFiles documentDetailsFiles = new clsDocumentDetailsFiles()
        //    {
        //        FileNum = itemCount,
        //        FilePath = DirectoryName,
        //        DocumentDetailsId = DocumentDetails.ID,
        //        FileName = itemCount.ToString() + "_" + item.FileName,
        //        ContentType = item.ContentType,
        //        FileLength = item.Length.ToString()
        //    };
        //    _context.DocumentDetailsFileses.Add(documentDetailsFiles);
        //}
        _context.SaveChanges();
        return new ResultDto<ResultAddNewDocumentDetailsFilesDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",//درج بدرستی صورت گرفت
        };
        //}
        //else
        //{
        //    return new ResultDto<ResultAddNewDocumentDetailsDto>()
        //    {
        //        IsSuccess = false,
        //        Message = "The submitted user is invalid",//کاربر ارسالی نامعتبر میباشد
        //        Data = new ResultAddNewDocumentDetailsDto()
        //    };
        //}
    }
}