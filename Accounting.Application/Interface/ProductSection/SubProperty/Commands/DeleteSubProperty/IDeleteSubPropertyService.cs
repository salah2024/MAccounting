using Accounting.Application.Services.ProductSection.SubProperty.Commands.DeleteSubProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Commands.DeleteSubProperty;

public interface IDeleteSubPropertyService
{
    ResultDto DeleteSubProperty(RequestDeleteSubPropertyDto request);
}