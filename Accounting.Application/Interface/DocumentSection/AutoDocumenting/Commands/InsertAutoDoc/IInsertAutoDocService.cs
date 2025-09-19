using Accounting.Application.Services.DocumentSection.AutoDocumenting.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;

public interface IInsertAutoDocService
{
    ResultDto InsertAutoDoc(InsertAutoDocFrm Request);
}
