using Accounting.Application.Services.ProductSection.SubProperty.Forms.UpdateSubProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Commands.UpdateSubProperty;

public interface IUpdateSubPropertyService
{
    ResultDto UpdateSubProperty(UpdateSubPropertyFrm reqFrm);
}