using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;

public interface IGetAllAutoDocumentingTypeService
{
    ResultDto<List<ResultGetAutoDocumentingTypeDto>> GetAllAutoDocumentingType();
}
