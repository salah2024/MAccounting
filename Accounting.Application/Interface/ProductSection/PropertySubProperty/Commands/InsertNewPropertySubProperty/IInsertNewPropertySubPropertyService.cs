using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;

public interface IInsertNewPropertySubPropertyService
{
    ResultDto InsertNewPropertySubProperty(NewPropertySubPropertyFrm reqFrm);
}