using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Commands.InsertBrandMedia;

public interface IInsertBrandMediaService
{
    ResultDto InsertBrandMedia(NewBrandMediaFrm request);
}