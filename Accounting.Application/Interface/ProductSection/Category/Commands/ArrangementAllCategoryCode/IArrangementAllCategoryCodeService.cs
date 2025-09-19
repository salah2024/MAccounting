using Accounting.Application.Services.ProductSection.Category.Commands.ArrangementAllCategoryCode;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.ArrangementAllCategoryCode;

public interface IArrangementAllCategoryCodeService
{
    ResultDto ArrangementAllCategoryCode(ArrangementAllCategoryCodeDto Request);
}