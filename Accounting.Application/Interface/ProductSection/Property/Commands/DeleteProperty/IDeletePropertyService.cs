using Accounting.Application.Services.ProductSection.Property.Commands.DeleteProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Commands.DeleteProperty;

public interface IDeletePropertyService
{
    ResultDto DeleteProperty(RequestDeletePropertyDto request);
}