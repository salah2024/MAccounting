using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;

public interface IDeleteProvinceCityTranslateService
{
    ResultDto DeleteProvinceCityTranslate(RequestDeleteProvinceCityTranslateDto reqFrm);
}