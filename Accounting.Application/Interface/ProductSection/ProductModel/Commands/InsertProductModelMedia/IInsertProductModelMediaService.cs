using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertProductModelMedia;

public interface IInsertProductModelMediaService
{
    ResultDto InsertProductModelMedia(NewProductModelMediaFrm request);
}