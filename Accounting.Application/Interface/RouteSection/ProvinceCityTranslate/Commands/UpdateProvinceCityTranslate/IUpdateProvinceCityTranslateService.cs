using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.UpdateProvinceCityTranslate;

public interface IUpdateProvinceCityTranslateService
{
    ResultDto UpdateProvinceCityTranslate(UpdateProvinceCityTranslateFrm reqFrm);
}