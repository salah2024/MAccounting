using Accounting.Application.Services.RouteSection.AreaTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.UpdateAreaTranslate;

public interface IUpdateAreaTranslateService
{
    ResultDto UpdateAreaTranslate(UpdateAreaTranslateFrm reqFrm);
}