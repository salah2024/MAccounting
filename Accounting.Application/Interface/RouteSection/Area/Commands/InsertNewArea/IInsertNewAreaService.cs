using Accounting.Application.Services.RouteSection.Area.Commands.InsertNewArea;
using Accounting.Application.Services.RouteSection.Area.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Area.Commands.InsertNewArea;

public interface IInsertNewAreaService
{
    ResultDto<ResultInsertNewAreaDto> InsertNewArea(NewAreaFrm Request);
}