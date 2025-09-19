using Accounting.Application.Services.ProductSection.Property.Forms.UpdateProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Commands.UpdateProperty;

public interface IUpdatePropertyService
{
    ResultDto UpdateProperty(UpdatePropertyFrm reqFrm);
}