using Accounting.Application.Services.ProductSection.Category.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.InsertCategoryMedia;

public interface IInsertCategoryMediaService
{
    ResultDto InsertCategoryMedia(NewCategoryMediaFrm request);
}