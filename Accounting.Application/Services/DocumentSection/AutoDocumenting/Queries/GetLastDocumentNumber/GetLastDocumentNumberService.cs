using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Document;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;

public class GetLastDocumentNumberService : IGetLastDocumentNumberService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetLastDocumentNumberService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<ResultGetLastDocumentNumberDto> GetLastDocumentNumber()
    {
        clsDocument Document = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
        long Number = 1;
        if (Document != null)
        {
            Number = Document.Number;
        }

        return new ResultDto<ResultGetLastDocumentNumberDto>()
        {
            IsSuccess = true,
            Data = new ResultGetLastDocumentNumberDto
            {
                Number = Number,
            },
            Message = "the Number was return correctly"
        };
    }
}
public class ResultGetLastDocumentNumberDto
{
    public long Number { get; set; }
}
