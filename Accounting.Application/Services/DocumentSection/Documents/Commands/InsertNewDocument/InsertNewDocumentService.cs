using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.InsertNewDocument;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Document;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.BaseInfo;

namespace Accounting.Application.Services.DocumentSection.Documents.Commands.InsertNewDocument;

public class InsertNewDocumentService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertNewDocumentService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    public async Task<ResultDto<ResultAddNewDocumentDto>> InsertNewDocument()
    {

        long number = 0;
        var document = _context.Documents.OrderByDescending(x => x.InsertDateTime).FirstOrDefault();
        if (document != null)
            number = document.Number + 1;
        else
            number = 1000;

        Guid DocumentTypeId = new Guid();
        clsBaseInfo? baseInfo = await _context.BaseInfos.Include(x => x.BaseInfoType).FirstOrDefaultAsync(x => x.Name.ToLower() == "normal" && x.BaseInfoType.Name.ToLower() == "documenttype");
        if (baseInfo != null)
            DocumentTypeId = baseInfo.ID;

        clsDocument Document = new clsDocument()
        {
            Number = number,
            Comment = "",
            Date = _now,
            Type = DocumentTypeId,
            IsTemp = true,
            InsertDateTime = _now,
            CreatorId = _userId,
            review = 1
        };
        Guid documentId = Document.ID;
        _context.Documents.Add(Document);

        await _context.SaveChangesAsync();

        string strMessage = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
        return new ResultDto<ResultAddNewDocumentDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultAddNewDocumentDto()
            {
                DocumentId = documentId,
                Number = number
            }
        };
    }
}