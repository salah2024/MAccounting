using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;

public interface IGetAllDocumentDetailsFilesService
{
    ResultDto<List<ResultGetAllDocumentDetailsFilesDto>> GetAllDocumentDetailsFiles(RequestGetAllDocumentDetailsFilesDto request);
}