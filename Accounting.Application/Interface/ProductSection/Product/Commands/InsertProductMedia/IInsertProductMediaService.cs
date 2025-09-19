using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Commands.InsertProductMedia;

public interface IInsertProductMediaService
{
    ResultDto InsertProductMedia(NewProductMediaFrm request);
}