using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;

public class GetAllDocumentDetailsFilesService : IGetAllDocumentDetailsFilesService
{
    private readonly IDataBaseContext _context;

    public GetAllDocumentDetailsFilesService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllDocumentDetailsFilesDto>> GetAllDocumentDetailsFiles(RequestGetAllDocumentDetailsFilesDto request)
    {
        int rowsCount = 0;
        List<ResultGetAllDocumentDetailsFilesDto> result = _context.DocumentDetailsFilesMedia.Include(x=>x.Media)
            .Where(x => x.DocumentDetailsId == request.DocumentDetailsId).AsEnumerable().Select(
                x => new ResultGetAllDocumentDetailsFilesDto()
                {
                    Id = x.ID,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.MediaType.Name,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath
                }).ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
        return new ResultDto<List<ResultGetAllDocumentDetailsFilesDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",//لیست بدرستی برگشت داده شد
            Data = result,
            ListCount = rowsCount
        };
    }
}