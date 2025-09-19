using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.UpdateDocumentDetailsFiles;

public interface IUpdateDocumentDetailsFilesService
{
    ResultDto UpdateDocumentDetailsFiles(UpdateDocumentDetailsFilesFrm reqFrm);
}