using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;

public interface IDeleteDocumentDetailsFilesService
{
    ResultDto DeleteDocumentDetailsFiles(RequestDeleteDocumentDetailsFilesDto request);
}