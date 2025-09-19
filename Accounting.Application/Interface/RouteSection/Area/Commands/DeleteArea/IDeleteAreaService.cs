using Accounting.Application.Services.RouteSection.Area.Commands.DeleteArea;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Area.Commands.DeleteArea;

public interface IDeleteAreaService
{
    ResultDto DeleteArea(RequestDeleteAreaForDetailsDto Request);
}