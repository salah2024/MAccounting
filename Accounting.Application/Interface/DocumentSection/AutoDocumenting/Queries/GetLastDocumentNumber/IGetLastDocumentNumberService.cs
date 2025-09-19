using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;

public interface IGetLastDocumentNumberService
{
    ResultDto<ResultGetLastDocumentNumberDto> GetLastDocumentNumber();
}
