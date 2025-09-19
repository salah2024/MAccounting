using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetDocumentDetailsFilesWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetDocumentDetailsFilesWithId;

public class GetDocumentDetailsFilesWithIdService : IGetDocumentDetailsFilesWithIdService
{
    private readonly IDataBaseContext _context;

    public GetDocumentDetailsFilesWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultDocumentDetailsFilesWithIdDto> GetDocumentDetailsFilesWithId(RequestDocumentDetailsFilesWithIdDto Request)
    {
        ResultDocumentDetailsFilesWithIdDto DocumentDetailsFiles = _context.DocumentDetailsFilesMedia.Include(x => x.Media).Where(x => x.ID == Request.DocumentDetailsFilesId)
            .Select(item => new ResultDocumentDetailsFilesWithIdDto
            {
                ContentType = item.Media.ContentType,
                FilePath = item.Media.FilePath + "/" + item.Media.FileName
            }).FirstOrDefault();
        return new ResultDto<ResultDocumentDetailsFilesWithIdDto>()
        {
            Data = DocumentDetailsFiles,
            IsSuccess = true,
            Message = "The record found",
        };
    }
}